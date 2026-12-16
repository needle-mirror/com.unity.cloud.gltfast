// SPDX-FileCopyrightText: 2023 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

#if UNITY_ENTITIES_GRAPHICS

using Unity.Cloud.Gltfast.Logging;
using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using Unity.Collections;
#if UNITY_ENTITIES_GRAPHICS
using Unity.Mathematics;
#endif

namespace Unity.Cloud.Gltfast
{

    /// <summary>
    /// Loads a glTF from a MonoBehaviour but instantiates Entities.
    /// Drop-in replacement for <see cref="GltfAsset"/>
    /// </summary>
    [BurstCompile]
    [MovedFrom(true, sourceNamespace: "GLTFast", sourceAssembly: "glTFast.dots")]
    public class GltfEntityAsset : GltfAssetBase
    {
        Entity m_SceneRoot;

        protected override IInstantiator<ISceneInstance> GetDefaultInstantiator(ICodeLogger logger)
        {
            var world = World.DefaultGameObjectInjectionWorld;
            var entityManager = world.EntityManager;
            m_SceneRoot = EntityUtils.CreateSceneRootEntity(world, name);
            var transformCached = transform;
            entityManager.SetComponentData(
                m_SceneRoot,
                new LocalTransform
                {
                    Position = transformCached.position,
                    Rotation = transformCached.rotation,
                    Scale = transformCached.localScale.x,
                });
            entityManager.SetComponentData(m_SceneRoot, new LocalToWorld { Value = float4x4.identity });
            return new EntityInstantiator(Importer, m_SceneRoot, logger, InstantiationSettings);
        }

        /// <summary>
        /// Removes previously instantiated scene(s)
        /// </summary>
        public override void ClearScenes()
        {
            if (m_SceneRoot != Entity.Null)
            {
                var entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
                EntityUtils.DestroyChildren(ref m_SceneRoot, ref entityManager);
                entityManager.DestroyEntity(m_SceneRoot);
                m_SceneRoot = Entity.Null;
            }
        }
    }
}
#endif // UNITY_ENTITIES_GRAPHICS
