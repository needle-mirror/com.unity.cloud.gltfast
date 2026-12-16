// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using Unity.Cloud.Gltfast.Addons;

namespace Unity.Cloud.Gltfast.Metadata
{
    /// <summary>
    /// Adds a <see cref="GltfNodeExtras"/> component to every instantiated <c>GameObject</c> whose
    /// glTF node carries <c>extras</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Opt-in per import via <see cref="Enable"/>, before loading starts:
    /// </para>
    /// <code>
    /// var gltfImport = new GltfImport();
    /// NodeExtrasAddonInstance.Enable(gltfImport);
    /// await gltfImport.LoadAsync(uri);
    /// </code>
    /// <para>
    /// Only <see cref="GameObjectInstantiator"/> (and types derived from it) is supported, because the
    /// per-node hook is one of its events. Design-time (Editor) imports are not covered.
    /// </para>
    /// </remarks>
    public class NodeExtrasAddonInstance : ImportAddonInstance
    {
        GltfImport m_GltfImport;
        readonly List<NodeExtrasApplier> m_Appliers = new();
        bool m_Disposed;

        /// <inheritdoc/>
        public override bool SupportsGltfExtension(string extensionName) => false;

        /// <inheritdoc/>
        public override void Inject(GltfImport gltfImport)
        {
            m_GltfImport = gltfImport;
            gltfImport.AddImportAddonInstance(this);
        }

        /// <inheritdoc/>
        public override void Inject(IInstantiator instantiator)
        {
            // GltfImport keeps calling this on every instantiation, even after an early Dispose.
            if (m_Disposed)
                return;

            if (instantiator is GameObjectInstantiator gameObjectInstantiator)
            {
                // Injection happens per instantiation and instantiations may overlap, each with its own
                // instantiator, so every applier lives until its own scene completes. Only one that
                // is still subscribed to this very instantiator (a reused one) is replaced, so it does
                // not add each component twice.
                m_Appliers.RemoveAll(applier =>
                {
                    if (applier.IsDisposed)
                        return true;
                    if (applier.Instantiator != gameObjectInstantiator)
                        return false;
                    applier.Dispose();
                    return true;
                });
                m_Appliers.Add(new NodeExtrasApplier(m_GltfImport, gameObjectInstantiator));
                return;
            }

            m_GltfImport?.Logger?.Warning(
                $"No {nameof(GltfNodeExtras)} components were added: they require a "
                + $"{nameof(GameObjectInstantiator)}, but instantiation uses "
                + $"{instantiator?.GetType().Name ?? "null"}.");
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            m_Disposed = true;
            if (disposing)
            {
                foreach (var applier in m_Appliers)
                    applier.Dispose();
                m_Appliers.Clear();
            }
        }
    }
}
