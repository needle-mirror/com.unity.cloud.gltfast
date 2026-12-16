// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using Unity.Cloud.Gltfast.Addons;
using Unity.Cloud.Gltfast.Objects;
using UnityEngine;

namespace Unity.Cloud.Gltfast.Documentation.Examples
{
    #region PointsMarkerAddon
    class PointsMarkerAddon : ImportAddonInstance, IMeshGenerator
    {
        GltfImport m_GltfImport;
        readonly HashSet<(int meshIndex, int primitiveIndex)> m_OmittedPrimitives = new();

        public MeshPrimitiveHandling GetMeshPrimitiveHandling(int meshIndex, int primitiveIndex)
        {
            if (!IsPoints(meshIndex, primitiveIndex))
            {
                return MeshPrimitiveHandling.Default;
            }

            m_OmittedPrimitives.Add((meshIndex, primitiveIndex));
            return MeshPrimitiveHandling.Omit;
        }

        public override void Inject(IInstantiator instantiator)
        {
            if (instantiator is GameObjectInstantiator gameObjectInstantiator)
            {
                gameObjectInstantiator.NodeCreated += AddMarkers;
                gameObjectInstantiator.EndSceneCompleted += OnEndScene;

                void OnEndScene()
                {
                    gameObjectInstantiator.NodeCreated -= AddMarkers;
                    gameObjectInstantiator.EndSceneCompleted -= OnEndScene;
                }
            }
            else if (m_OmittedPrimitives.Count > 0)
            {
                m_GltfImport.Logger?.Warning($"{instantiator.GetType().Name} adds no markers for omitted points.");
            }
        }

        void AddMarkers(uint nodeIndex, GameObject gameObject)
        {
            if (m_GltfImport.GetSourceNode((int)nodeIndex).Mesh is not { } meshIndex)
            {
                return;
            }

            var primitiveCount = m_GltfImport.GetSourceMesh(meshIndex).Primitives.Count;
            for (var primitiveIndex = 0; primitiveIndex < primitiveCount; primitiveIndex++)
            {
                if (m_OmittedPrimitives.Contains((meshIndex, primitiveIndex)))
                {
                    var marker = new GameObject($"Points {primitiveIndex}");
                    marker.transform.SetParent(gameObject.transform, false);
                }
            }
        }

        bool IsPoints(int meshIndex, int primitiveIndex)
        {
            return m_GltfImport.GetSourceMeshPrimitive(meshIndex, primitiveIndex).Mode == PrimitiveMode.Points;
        }

        public override void Inject(GltfImport gltfImport)
        {
            m_GltfImport = gltfImport;
            gltfImport.AddImportAddonInstance(this);
        }

        public override bool SupportsGltfExtension(string extensionName) => false;
        protected override void Dispose(bool disposing) { }
    }
    #endregion
}
