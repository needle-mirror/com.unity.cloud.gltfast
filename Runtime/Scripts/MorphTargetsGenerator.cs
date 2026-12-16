// SPDX-FileCopyrightText: 2023 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Cloud.Gltfast.Logging;
using Unity.Cloud.Gltfast.Objects;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Profiling;
using Mesh = UnityEngine.Mesh;

namespace Unity.Cloud.Gltfast
{

    class MorphTargetsGenerator : IDisposable
    {
        readonly MorphTargetNames m_MorphTargetNames;
        readonly BufferStore m_Buffers;
        readonly Deferrer m_Deferrer;

        MorphTargetGenerator[] m_Contexts;
        NativeArray<JobHandle> m_Handles;

        public MorphTargetsGenerator(
            int vertexCount,
            int subMeshCount,
            int morphTargetCount,
            IReadOnlyList<string> morphTargetNames,
            bool hasNormals,
            bool hasTangents,
            BufferStore buffers,
            Deferrer deferrer,
            ICodeLogger logger
            )
        {
            m_MorphTargetNames = new MorphTargetNames(morphTargetNames);
            m_Buffers = buffers;
            m_Deferrer = deferrer;

            m_Contexts = new MorphTargetGenerator[morphTargetCount];
            for (var i = 0; i < morphTargetCount; i++)
            {
                m_Contexts[i] = new MorphTargetGenerator(vertexCount, hasNormals, hasTangents);
            }
            m_Handles = new NativeArray<JobHandle>(morphTargetCount * subMeshCount, VertexBufferGeneratorBase.defaultAllocator);
        }

        public bool AddMorphTarget(
            int offset,
            int vertexCount,
            int subMesh,
            int morphTargetIndex,
            MorphTarget morphTarget,
            ICodeLogger logger
            )
        {
            var morphTargetGenerator = m_Contexts[morphTargetIndex];
            var jobHandle = morphTargetGenerator.ScheduleMorphTargetJobs(
                morphTarget,
                offset,
                vertexCount,
                m_Buffers,
                logger
                );
            if (jobHandle.HasValue)
            {
                m_Handles[subMesh * m_Contexts.Length + morphTargetIndex] = jobHandle.Value;
            }
            else
            {
                return false;
            }
            return true;
        }

        public JobHandle GetJobHandle()
        {
            var handle = m_Handles.Length > 1 ? JobHandle.CombineDependencies(m_Handles) : m_Handles[0];
            m_Handles.Dispose();
            return handle;
        }

        public async Task ApplyOnMeshAndDisposeAsync(Mesh mesh)
        {
            for (var index = 0; index < m_Contexts.Length; index++)
            {
                var context = m_Contexts[index];
                context.AddToMesh(mesh, m_MorphTargetNames.GetBlendShapeName(index));
                context.Dispose();
                await m_Deferrer.YieldAsync();
            }
            m_Contexts = null;
        }

        internal bool IsDisposed => m_Contexts == null && !m_Handles.IsCreated;

        public void Dispose()
        {
            if (m_Contexts != null)
            {
                foreach (var context in m_Contexts)
                {
                    context?.Dispose();
                }

                m_Contexts = null;
            }

            if (m_Handles.IsCreated)
            {
                m_Handles.Dispose();
            }
        }
    }

    sealed class MorphTargetGenerator : IDisposable
    {
        Vector3[] m_Positions;
        Vector3[] m_Normals;
        Vector3[] m_Tangents;

        PinnedManagedArray m_PositionsPin;
        PinnedManagedArray m_NormalsPin;
        PinnedManagedArray m_TangentsPin;

        public MorphTargetGenerator(int vertexCount, bool hasNormals, bool hasTangents)
        {
            m_Positions = new Vector3[vertexCount];
            m_PositionsPin.Pin(m_Positions);

            if (hasNormals)
            {
                m_Normals = new Vector3[vertexCount];
                m_NormalsPin.Pin(m_Normals);
            }

            if (hasTangents)
            {
                m_Tangents = new Vector3[vertexCount];
                m_TangentsPin.Pin(m_Tangents);
            }
        }

        internal bool IsAnyHandleAllocated =>
            m_PositionsPin.IsAllocated || m_NormalsPin.IsAllocated || m_TangentsPin.IsAllocated;

        public unsafe JobHandle? ScheduleMorphTargetJobs(
            MorphTarget morphTarget,
            int offset,
            int vertexCount,
            BufferStore buffers,
            ICodeLogger logger
        )
        {
            Profiler.BeginSample("ScheduleMorphTargetJobs");

            if (!TryGetAccessor(buffers, morphTarget.Position.Value, vertexCount, logger, out var posAcc))
            {
                Profiler.EndSample();
                return null;
            }

            var jobCount = 1;
            if (posAcc.IsSparse && posAcc.BufferView.HasValue)
                jobCount++;

            Accessor nrmAcc = null;

            if (morphTarget.Normal.HasValue)
            {
                if (!TryGetAccessor(buffers, morphTarget.Normal.Value, vertexCount, logger, out nrmAcc))
                {
                    Profiler.EndSample();
                    return null;
                }
                jobCount += nrmAcc.IsSparse && nrmAcc.BufferView.HasValue ? 2 : 1;
            }

            Accessor tanAcc = null;

            if (morphTarget.Tangent.HasValue)
            {
                if (!TryGetAccessor(buffers, morphTarget.Tangent.Value, vertexCount, logger, out tanAcc))
                {
                    Profiler.EndSample();
                    return null;
                }
                jobCount += tanAcc.IsSparse && tanAcc.BufferView.HasValue ? 2 : 1;
            }

            var handles = new NativeArray<JobHandle>(jobCount, VertexBufferGeneratorBase.defaultAllocator);
            var handleIndex = 0;

            if (!SchedulePositionsJobs(
                    offset, buffers, morphTarget.Position.Value,
                    posAcc, handles, ref handleIndex, logger)
                || (nrmAcc != null
                    && !ScheduleNormalsJobs(
                        offset,
                        buffers,
                        morphTarget.Normal.Value,
                        nrmAcc,
                        handles,
                        ref handleIndex,
                        logger))
                || (tanAcc != null
                    && !ScheduleTangentsJobs(
                        offset, buffers, morphTarget.Tangent.Value, tanAcc,
                        handles, ref handleIndex, logger))
                )
            {
                VertexBufferGeneratorBase.CompleteAndDispose(handles);
                Profiler.EndSample();
                return null;
            }

            var handle = jobCount > 1 ? JobHandle.CombineDependencies(handles) : handles[0];
            handles.Dispose();
            Profiler.EndSample();
            return handle;
        }

        static bool TryGetAccessor(
            BufferStore buffers,
            int index,
            int vertexCount,
            ICodeLogger logger,
            out Accessor accessor
            )
        {
            accessor = buffers.GetAccessor(index);
            if (accessor == null || accessor.Count > vertexCount)
            {
                logger?.Error(LogCode.AccessorAccessFailed, index.ToString());
                return false;
            }
            return true;
        }

        unsafe bool SchedulePositionsJobs(
            int offset,
            BufferStore buffers,
            int accessorIndex,
            Accessor posAcc,
            NativeArray<JobHandle> handles,
            ref int handleIndex,
            ICodeLogger logger
            )
        {
            fixed (void* dest = &m_Positions[offset])
            {
                return ScheduleVector3Jobs(
                    buffers, accessorIndex, posAcc, (float3*)dest, handles, ref handleIndex, logger);
            }
        }

        unsafe bool ScheduleNormalsJobs(
            int offset,
            BufferStore buffers,
            int normalsIndex,
            Accessor nrmAcc,
            NativeArray<JobHandle> handles,
            ref int handleIndex,
            ICodeLogger logger
            )
        {
            fixed (void* dest = &(m_Normals[offset]))
            {
                return ScheduleVector3Jobs(
                    buffers, normalsIndex, nrmAcc, (float3*)dest, handles, ref handleIndex, logger);
            }
        }

        unsafe bool ScheduleTangentsJobs(
            int offset,
            BufferStore buffers,
            int tangentsIndex,
            Accessor tanAcc,
            NativeArray<JobHandle> handles,
            ref int handleIndex,
            ICodeLogger logger
            )
        {
            fixed (void* dest = &(m_Tangents[offset]))
            {
                return ScheduleVector3Jobs(
                    buffers, tangentsIndex, tanAcc, (float3*)dest, handles, ref handleIndex, logger);
            }
        }

        static unsafe bool ScheduleVector3Jobs(
            BufferStore buffers,
            int accessorIndex,
            Accessor accessor,
            float3* dest,
            NativeArray<JobHandle> handles,
            ref int handleIndex,
            ICodeLogger logger
            )
        {
            JobHandle? h = null;
            if (accessor.BufferView.HasValue)
            {
                h = VertexBufferGeneratorBase.GetVector3Job(
                    buffers,
                    accessorIndex,
                    accessor,
                    dest,
                    12,
                    logger,
                    accessor.Normalized,
                    false
                );
                if (!h.HasValue)
                {
                    return false;
                }
                handles[handleIndex] = h.Value;
                handleIndex++;
            }
            if (accessor.IsSparse)
            {
                if (!VertexBufferGeneratorBase.TryGetVector3SparseData(
                        buffers, accessor, logger, out var indexData, out var valueData))
                {
                    return false;
                }
                handles[handleIndex] = VertexBufferGeneratorBase.GetVector3SparseJob(
                    indexData,
                    valueData,
                    accessor.Sparse.Count,
                    accessor.Sparse.Indices.ComponentType,
                    accessor.ComponentType,
                    dest,
                    12,
                    dependsOn: ref h,
                    accessor.Normalized
                );
                handleIndex++;
            }

            return true;
        }

        public void AddToMesh(Mesh mesh, string name)
        {
            Profiler.BeginSample("AddBlendShapeFrame");
            mesh.AddBlendShapeFrame(name, 1f, m_Positions, m_Normals, m_Tangents);
            Profiler.EndSample();
        }

        public void Dispose()
        {
            FreeAll();
            GC.SuppressFinalize(this);
        }

        ~MorphTargetGenerator() => FreeAll();

        void FreeAll()
        {
            m_PositionsPin.Release();
            m_NormalsPin.Release();
            m_TangentsPin.Release();

            m_Positions = null;
            m_Normals = null;
            m_Tangents = null;
        }
    }
}
