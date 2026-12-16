// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;

namespace Unity.Cloud.Gltfast.Metadata
{
    /// <summary>
    /// Attaches <see cref="GltfNodeExtras"/> to instantiated node <c>GameObject</c>s.
    /// </summary>
    /// <remarks>
    /// <see cref="GameObjectInstantiator.NodeCreated"/> is synchronous and there is no defer agent on
    /// this path, so a node-heavy glTF pays for all of its <c>AddComponent</c> calls within one frame.
    /// </remarks>
    class NodeExtrasApplier : IDisposable
    {
        readonly GltfImport m_GltfImport;
        GameObjectInstantiator m_Instantiator;

        internal GameObjectInstantiator Instantiator => m_Instantiator;

        internal bool IsDisposed => m_Instantiator == null;

        internal NodeExtrasApplier(GltfImport gltfImport, GameObjectInstantiator instantiator)
        {
            m_GltfImport = gltfImport;
            m_Instantiator = instantiator;
            m_Instantiator.NodeCreated += OnNodeCreated;
            m_Instantiator.EndSceneCompleted += Dispose;
        }

        public void Dispose()
        {
            if (m_Instantiator == null)
                return;
            m_Instantiator.NodeCreated -= OnNodeCreated;
            m_Instantiator.EndSceneCompleted -= Dispose;
            m_Instantiator = null;
        }

        void OnNodeCreated(uint nodeIndex, GameObject gameObject)
        {
            var nodes = m_GltfImport?.Root?.Nodes;
            if (nodes == null || nodeIndex >= nodes.Count)
                return;

            // An absent extras (including "extras": null) leaves the property null, which is the
            // signal to add no component at all. An empty object or array is a value and is kept.
            var extras = nodes[(int)nodeIndex]?.Extras;
            if (extras == null)
                return;

            if (!extras.TryGetRawUtf8(out var utf8Json))
            {
                m_GltfImport.Logger?.Warning(
                    $"Could not encode the extras of node {nodeIndex}; no "
                    + $"{nameof(GltfNodeExtras)} was added.");
                return;
            }

            // GltfNodeExtras is [DisallowMultipleComponent], so AddComponent would log and return null
            // if something already added one.
            if (gameObject.TryGetComponent<GltfNodeExtras>(out var component))
                component.SetRawUtf8(utf8Json);
            else
                gameObject.AddComponent<GltfNodeExtras>().SetRawUtf8(utf8Json);
        }
    }
}
