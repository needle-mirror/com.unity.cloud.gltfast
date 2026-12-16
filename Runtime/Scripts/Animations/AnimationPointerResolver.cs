// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

#if UNITY_ANIMATION

using System;
using System.Collections.Generic;
using Unity.Cloud.Gltfast.Objects;
using UnityEngine;
using UnityEngine.Rendering;

namespace Unity.Cloud.Gltfast.Animations
{
    sealed class AnimationPointerResolver
    {
        readonly Root m_Root;
        readonly INodeHierarchyInfo m_NodeHierarchyInfo;
        readonly FlatArray<MeshAssignment> m_MeshAssignments;

        List<RendererTarget> m_Renderers;

        internal AnimationPointerResolver(
            Root root,
            INodeHierarchyInfo nodeHierarchyInfo,
            FlatArray<MeshAssignment> meshAssignments
            )
        {
            m_Root = root;
            m_NodeHierarchyInfo = nodeHierarchyInfo;
            m_MeshAssignments = meshAssignments;
        }

        List<RendererTarget> GetRenderers()
        {
            if (m_Renderers != null)
            {
                return m_Renderers;
            }

            m_Renderers = new List<RendererTarget>();
            if (m_Root.Nodes == null)
            {
                return m_Renderers;
            }

            for (var nodeIndex = 0; nodeIndex < m_Root.Nodes.Count; nodeIndex++)
            {
                var node = m_Root.Nodes[nodeIndex];
                if (!GltfIndex.TryGetElement(m_Root.Meshes, node.Mesh, out var gltfMesh))
                {
                    continue;
                }

                var instancing = node.Extensions?.MeshGpuInstancing?.Attributes;
                var skinned = GltfIndex.TryGetElement(m_Root.Skins, node.Skin, out _);
                var meshIndex = node.Mesh.Value;
                for (var meshNumeration = 0; meshNumeration < m_MeshAssignments.GetLength(meshIndex); meshNumeration++)
                {
                    var assignment = m_MeshAssignments.GetValue(meshIndex, meshNumeration);
                    var meshName = GltfImport.GetMeshResultName(assignment.mesh, meshNumeration);
                    if (instancing != null)
                    {
                        var instanceCount =
                            (instancing.Scale ?? instancing.Rotation ?? instancing.Translation) is { } accessor
                                ? m_Root.Accessors[accessor].Count
                                : 0;
                        for (var i = 0; i < instanceCount; i++)
                        {
                            var path = AnimationUtils.CreateAnimationPath(
                                nodeIndex, m_NodeHierarchyInfo, $"{meshName}_i{i}");
                            m_Renderers.Add(new RendererTarget(nodeIndex, path, typeof(MeshRenderer), null));
                        }

                        continue;
                    }

                    var mesh = assignment.mesh;
                    var skinnedMesh = mesh.blendShapeCount > 0
                        || (skinned && mesh.HasVertexAttribute(VertexAttribute.BlendIndices));
                    var type = skinnedMesh ? typeof(SkinnedMeshRenderer) : typeof(MeshRenderer);
                    var materials = new List<int>();
                    foreach (var primitiveIndex in assignment.primitives)
                    {
                        var material = gltfMesh.Primitives[primitiveIndex].Material ?? -1;
                        if (!materials.Contains(material))
                        {
                            materials.Add(material);
                        }
                    }

                    m_Renderers.Add(new RendererTarget(
                        nodeIndex,
                        AnimationUtils.CreateAnimationPath(
                            nodeIndex, m_NodeHierarchyInfo, meshNumeration > 0 ? meshName : null),
                        type,
                        materials.ToArray()
                    ));
                }
            }

            return m_Renderers;
        }

        readonly struct RendererTarget
        {
            internal readonly int Node;
            internal readonly string Path;
            internal readonly Type Type;
            internal readonly int[] Materials;

            internal RendererTarget(int node, string path, Type type, int[] materials)
            {
                Node = node;
                Path = path;
                Type = type;
                Materials = materials;
            }
        }
    }
}
#endif // UNITY_ANIMATION
