// SPDX-FileCopyrightText: 2023 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace Unity.Cloud.Gltfast
{
    using Logging;

    /// <summary>
    /// Base component for code-less loading of glTF files
    /// </summary>
    [MovedFrom(true, sourceNamespace: "GLTFast", sourceAssembly: "glTFast")]
    public class GltfAsset : GltfAssetBase
    {
        /// <summary>
        /// If true, the first animation clip starts playing right after instantiation.
        /// </summary>
        public bool PlayAutomatically
        {
            get => playAutomatically;
            set => playAutomatically = value;
        }

        [SerializeField]
        [Tooltip("If true, the first animation clip starts playing right after instantiation")]
        bool playAutomatically = true;

        GameObjectSceneInstance m_SceneInstance;

        GameObjectInstantiator m_Instantiator;

#if UNITY_ANIMATION
        Animation m_LegacyAnimation;

        bool IsLegacyAnimationCleared =>
            m_SceneInstance == null && m_Instantiator == null && m_LegacyAnimation != null;
#endif

        /// <summary>
        /// Latest scene's instance.
        /// </summary>
        public GameObjectSceneInstance SceneInstance
        {
            get => m_SceneInstance;
            protected set
            {
                m_SceneInstance = value;
#if UNITY_ANIMATION
                m_LegacyAnimation = value?.LegacyAnimation;
#endif
            }
        }

        /// <inheritdoc />
        protected override IInstantiator<ISceneInstance> GetDefaultInstantiator(ICodeLogger logger)
        {
#if UNITY_ANIMATION
            if (IsLegacyAnimationCleared)
            {
                DestroyImmediate(m_LegacyAnimation);
                m_LegacyAnimation = null;
            }
#endif
            m_Instantiator = new GameObjectInstantiator(Importer, transform, logger, InstantiationSettings);
            return m_Instantiator;
        }

        /// <inheritdoc />
        protected override void PostInstantiation(ISceneInstance sceneInstance, bool success)
        {
#if UNITY_ANIMATION
            var clearedLegacyAnimation = IsLegacyAnimationCleared ? m_LegacyAnimation : null;
#endif
            SceneInstance = sceneInstance as GameObjectSceneInstance;
#if UNITY_ANIMATION
            // An instantiation that failed after AddAnimation leaves no scene instance, but the component is on this GameObject.
            if (m_LegacyAnimation == null)
            {
                m_LegacyAnimation = m_Instantiator == null
                    ? clearedLegacyAnimation
                    : m_Instantiator.SceneInstance?.LegacyAnimation;
            }
#endif
            if (sceneInstance != null && SceneInstance == null)
            {
                Importer?.Logger?.Error(
                    $"{nameof(SceneInstance)} stays null: expected a {nameof(GameObjectSceneInstance)}, got {sceneInstance.GetType().Name}.");
            }
#if UNITY_ANIMATION
            if (playAutomatically)
                SceneInstance?.LegacyAnimation?.Play();
#endif
            base.PostInstantiation(sceneInstance, success);
        }

        /// <inheritdoc />
        public override void ClearScenes()
        {
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
#if UNITY_ANIMATION
            if (m_LegacyAnimation != null)
            {
                Destroy(m_LegacyAnimation);
            }
#endif
            m_SceneInstance = null;
            m_Instantiator = null;
        }
    }
}
