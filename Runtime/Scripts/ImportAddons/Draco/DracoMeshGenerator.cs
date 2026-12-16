// SPDX-FileCopyrightText: 2023 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

#if DRACO_IS_RECENT

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
#if DRACO_6_OR_NEWER
using Unity.Cloud.Draco;
#else
using Draco;
#endif
using Unity.Cloud.Gltfast.Logging;
using Unity.Cloud.Gltfast.Objects;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Rendering;
using Mesh = UnityEngine.Mesh;

namespace Unity.Cloud.Gltfast.Addons
{
    static class DracoMeshGenerator
    {
        const int k_MaxUvSetCount = 8;

        public static Task<GeneratedMesh> GenerateMeshAsync(
            IReadOnlyList<MeshPrimitive> primitives,
            string meshName,
            GltfImport gltf
            )
        {
            var logger = gltf.Logger;
            var needsNormals = false;
            var needsTangents = false;
            var bounds = new Bounds[primitives.Count];

            for (var index = 0; index < primitives.Count; index++)
            {
                var primitive = primitives[index];
                Assert.IsTrue(primitive.IsDracoCompressed);

                if (bounds != null)
                {
                    var subMeshBounds = GetAccessor(gltf.Root, primitive.Attributes.Position)?.TryGetBounds();
                    if (subMeshBounds.HasValue)
                    {
                        bounds[index] = subMeshBounds.Value;
                    }
                    else
                    {
                        logger?.Error(LogCode.MeshBoundsMissing, primitive.Attributes.Position.ToString());
                        bounds = null;
                    }
                }

                if (!primitive.Material.HasValue)
                {
                    needsNormals = true;
                }
                else
                {
                    var material = gltf.GetSourceMaterial(primitive.Material.Value);
                    needsNormals |= material.RequiresNormals;
                    needsTangents |= material.RequiresTangents;
                }
            }

            var decodeSettings = DecodeSettings.ConvertSpace;
            if (needsTangents)
            {
                decodeSettings |= DecodeSettings.RequireNormalsAndTangents;
            }
            else if (needsNormals)
            {
                decodeSettings |= DecodeSettings.RequireNormals;
            }
            if (primitives[0].Targets is { Count: > 0 })
            {
                decodeSettings |= DecodeSettings.ForceUnityVertexLayout;
            }
            if (bounds != null)
            {
                decodeSettings |= DecodeSettings.DontCalculateBounds;
            }

            return TryGetEncodedData(primitives, gltf, out var bufferData, out var encodedData)
                ? DecodeAsync(bufferData, encodedData, primitives, decodeSettings, bounds, meshName)
                : Task.FromResult(default(GeneratedMesh));
        }

        static Accessor GetAccessor(Root root, int? accessorIndex)
        {
            var accessors = root.Accessors;
            return accessorIndex is { } index && accessors != null && index >= 0 && index < accessors.Count
                ? accessors[index]
                : null;
        }

        static bool TryGetEncodedData(
            IReadOnlyList<MeshPrimitive> primitives,
            GltfImport gltf,
            out IGltfBufferData bufferData,
            out NativeArray<byte>.ReadOnly[] encodedData
            )
        {
            bufferData = gltf.LeaseBufferData();
            encodedData = new NativeArray<byte>.ReadOnly[primitives.Count];
            for (var index = 0; index < primitives.Count; index++)
            {
                var bufferViewIndex = primitives[index].Extensions.DracoMeshCompression.BufferView;
                if (bufferViewIndex is not { } bufferView
                    || bufferData.GetBufferView(bufferView, out encodedData[index], out _)
                    != BufferAccessStatus.Success)
                {
                    gltf.Logger?.Error(LogCode.BufferViewAccessFailed, bufferViewIndex?.ToString() ?? "null");
                    bufferData.Dispose();
                    bufferData = null;
                    encodedData = null;
                    return false;
                }
            }

            return true;
        }

        static async Task<GeneratedMesh> DecodeAsync(
            IGltfBufferData bufferData,
            NativeArray<byte>.ReadOnly[] encodedData,
            IReadOnlyList<MeshPrimitive> primitives,
            DecodeSettings decodeSettings,
            Bounds[] bounds,
            string meshName
            )
        {
            Mesh mesh;
            try
            {
                mesh = await DracoDecoder.DecodeMesh(encodedData, decodeSettings, GenerateAttributeIdMaps(primitives));
            }
            finally
            {
                bufferData.Dispose();
            }

            if (mesh is null)
            {
                return default;
            }

            if (bounds != null)
            {
                UpdateSubMeshBounds(0);
                var overallBounds = bounds[0];
                for (var i = 1; i < mesh.subMeshCount; i++)
                {
                    UpdateSubMeshBounds(i);
                    overallBounds.Encapsulate(bounds[i]);
                }
                mesh.bounds = overallBounds;
            }

            mesh.name = meshName;

            return new GeneratedMesh(mesh, true);

            void UpdateSubMeshBounds(int i)
            {
                var subMeshDescriptor = mesh.GetSubMesh(i);
                subMeshDescriptor.bounds = bounds[i];
                mesh.SetSubMesh(
                    i,
                    subMeshDescriptor,
                    MeshUpdateFlags.DontValidateIndices
                    | MeshUpdateFlags.DontResetBoneBounds
                    | MeshUpdateFlags.DontNotifyMeshUsers
                    | MeshUpdateFlags.DontRecalculateBounds
                );
            }
        }

        static Dictionary<VertexAttribute, int>[] GenerateAttributeIdMaps(IReadOnlyList<MeshPrimitive> primitives)
        {
            var results = new Dictionary<VertexAttribute, int>[primitives.Count];
            for (var i = 0; i < primitives.Count; i++)
            {
                var attributes = primitives[i].Extensions.DracoMeshCompression.Attributes;
                var result = new Dictionary<VertexAttribute, int>();
                results[i] = result;
                if (attributes.Position.HasValue)
                    result[VertexAttribute.Position] = attributes.Position.Value;
                if (attributes.Normal.HasValue)
                    result[VertexAttribute.Normal] = attributes.Normal.Value;
                if (attributes.Tangent.HasValue)
                    result[VertexAttribute.Tangent] = attributes.Tangent.Value;
                if (attributes.GetColor(0) is { } color)
                    result[VertexAttribute.Color] = color;
                var uvCount = Math.Min(attributes.GetTexCoordsCount(), k_MaxUvSetCount);
                for (var uv = 0; uv < uvCount; uv++)
                {
                    if (attributes.GetTexCoord(uv) is { } accessor)
                        result[(VertexAttribute)((int)VertexAttribute.TexCoord0 + uv)] = accessor;
                }
                if (attributes.GetWeight(0) is { } weights)
                    result[VertexAttribute.BlendWeight] = weights;
                if (attributes.GetJoint(0) is { } joints)
                    result[VertexAttribute.BlendIndices] = joints;
            }

            return results;
        }
    }
}
#endif // DRACO_IS_RECENT
