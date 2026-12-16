// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

#if UNITY_ENTITIES_GRAPHICS

using Unity.Entities;

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// Descriptor of a glTF scene instantiated as Entities.
    /// </summary>
    public sealed class EntitySceneInstance : ISceneInstance
    {
        /// <summary>
        /// Root <see cref="Entity"/> the scene's root nodes are parented to, or <see cref="Entity.Null"/> when they have no parent.
        /// </summary>
        public Entity SceneRoot { get; }

        internal EntitySceneInstance(Entity sceneRoot)
        {
            SceneRoot = sceneRoot;
        }
    }
}
#endif // UNITY_ENTITIES_GRAPHICS
