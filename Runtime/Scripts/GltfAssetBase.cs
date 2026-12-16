// SPDX-FileCopyrightText: 2023 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace Unity.Cloud.Gltfast
{
    using Loading;
    using Logging;
    using Materials;

    /// <summary>
    /// Base component for code-less loading of glTF files
    /// </summary>
    [MovedFrom(true, sourceNamespace: "GLTFast", sourceAssembly: "glTFast")]
    public abstract class GltfAssetBase : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("URL to load the glTF from. Loading local file paths works by prefixing them with \"file://\"")]
        string url;

        [SerializeField]
        [Tooltip("Automatically load at start.")]
        bool loadOnStartup = true;

        [SerializeField]
        [Tooltip("Override scene to load (-1 loads glTFs default scene)")]
        int sceneId = -1;

        [SerializeField]
        [Tooltip("If checked, url is treated as relative StreamingAssets path.")]
        bool streamingAsset;

        [SerializeField]
        ImportSettings importSettings;

        [SerializeField]
        InstantiationSettings instantiationSettings;

        /// <summary>
        /// URL to load the glTF from
        /// Loading local file paths works by prefixing them with "file://"
        /// </summary>
        public string Url
        {
            get => url;
            set => url = value;
        }

        /// <summary>
        /// Automatically load at start
        /// </summary>
        public bool LoadOnStartup
        {
            get => loadOnStartup;
            set => loadOnStartup = value;
        }

        /// <summary>
        /// Scene to load (-1 loads glTFs default scene)
        /// </summary>
        public int SceneId
        {
            get => sceneId;
            set => sceneId = value;
        }

        /// <summary>
        /// If true, url is treated as relative StreamingAssets path
        /// </summary>
        public bool StreamingAsset
        {
            get => streamingAsset;
            set => streamingAsset = value;
        }

        /// <inheritdoc cref="Unity.Cloud.Gltfast.ImportSettings"/>
        public ImportSettings ImportSettings
        {
            get => importSettings;
            set => importSettings = value;
        }

        /// <inheritdoc cref="Unity.Cloud.Gltfast.InstantiationSettings"/>
        public InstantiationSettings InstantiationSettings
        {
            get => instantiationSettings;
            set => instantiationSettings = value;
        }

        /// <summary>
        /// Final URL, considering all options (like <see cref="StreamingAsset"/>)
        /// </summary>
        // ReSharper disable once MemberCanBePrivate.Global
        public string FullUrl => streamingAsset
            ? Path.Combine(Application.streamingAssetsPath, url)
            : url;

        /// <summary>
        /// Instance used for loading the glTF's content
        /// </summary>
        // ReSharper disable once MemberCanBeProtected.Global
        public GltfImport Importer { get; protected set; }

        /// <summary>
        /// Indicates whether the glTF was loaded (no matter if successfully or not)
        /// </summary>
        /// <value>True when loading routine ended, false otherwise.</value>
        public bool IsDone => Importer != null && Importer.LoadingDone;

        /// <summary>
        /// Scene ID of the recently instantiated scene. Null if there was no
        /// scene instantiated (successfully).
        /// </summary>
        public int? CurrentSceneId { get; protected set; }

        /// <summary>
        /// Called at initialization phase
        /// </summary>
        protected virtual async void Start()
        {
            if (loadOnStartup && !string.IsNullOrEmpty(url))
            {
                await LoadAsync(FullUrl);
            }
        }

        [Obsolete("Load has been renamed to LoadAsync. (UnityUpgradable) -> LoadAsync(*)", true)]
        public Task<bool> Load(
            string gltfUrl,
            IDownloadProvider downloadProvider = null,
            FrameBudget? frameBudget = null,
            IMaterialGenerator materialGenerator = null,
            ICodeLogger logger = null
            )
            => LoadAsync(gltfUrl, downloadProvider, frameBudget, materialGenerator, logger);

        /// <summary>
        /// Method for manual loading with custom <see cref="IDownloadProvider"/> and <see cref="FrameBudget"/>.
        /// After loading, it instantiates the scene <see cref="SceneId"/> refers to, or the main scene if that is
        /// negative.
        /// </summary>
        /// <param name="gltfUrl">URL of the glTF file.</param>
        /// <param name="downloadProvider">Download Provider for custom loading (e.g. caching or HTTP authorization)</param>
        /// <param name="frameBudget">Main-thread time the loading may spend per frame, to keep the frame rate
        /// responsive. Null follows <see cref="FrameBudget.Default"/>.</param>
        /// <param name="materialGenerator">Used to convert glTF materials to <see cref="Material"/> instances</param>
        /// <param name="logger">Custom logger for reporting messages. Default behavior is inherited from the <see cref="Unity.Cloud.Gltfast.GltfImport(Unity.Cloud.Gltfast.Loading.IDownloadProvider, System.Nullable{Unity.Cloud.Gltfast.FrameBudget}, Unity.Cloud.Gltfast.Materials.IMaterialGenerator, Unity.Cloud.Gltfast.Logging.ICodeLogger)"/> constructor that this method forwards to.</param>
        /// <returns>True if both loading and instantiation succeeded, which includes a glTF that defines no main
        /// scene while <see cref="SceneId"/> is negative.</returns>
        public virtual async Task<bool> LoadAsync(
            string gltfUrl,
            IDownloadProvider downloadProvider = null,
            FrameBudget? frameBudget = null,
            IMaterialGenerator materialGenerator = null,
            ICodeLogger logger = null
            )
        {
            logger ??= ConsoleLogger.Instance;
            Importer = new GltfImport(downloadProvider, frameBudget, materialGenerator, logger);
            var success = await Importer.LoadAsync(gltfUrl, importSettings);
            if (success)
            {
                await Importer.Deferrer.YieldAsync();
                var sceneInstance = sceneId >= 0
                    ? await InstantiateSceneAsync(sceneId, logger)
                    : await InstantiateAsync(logger);
                success = sceneInstance != null || (sceneId < 0 && LoadedWithoutMainScene);
            }
            return success;
        }

        [Obsolete("Instantiate has been renamed to InstantiateAsync. (UnityUpgradable) -> InstantiateAsync(*)", true)]
        public Task<ISceneInstance> Instantiate(ICodeLogger logger = null)
        {
            return InstantiateAsync(logger);
        }

        /// <summary>
        /// Creates an instance of the main scene
        /// </summary>
        /// <param name="logger">Custom logger for reporting messages. Defaults to the shared <see cref="Unity.Cloud.Gltfast.Logging.ConsoleLogger.Instance"/> (writes to Unity's Console) when <c>null</c> is passed. Pass <see cref="Unity.Cloud.Gltfast.Logging.NullLogger.Instance"/> (or <c>new NullLogger()</c>) to suppress all output.</param>
        /// <returns>The instantiated scene, or null if nothing was instantiated.</returns>
        // ReSharper disable once MemberCanBeProtected.Global
        public async Task<ISceneInstance> InstantiateAsync(ICodeLogger logger = null)
        {
            if (Importer == null) return null;
            if (LoadedWithoutMainScene)
            {
                CurrentSceneId = Importer.DefaultSceneIndex;
                PostInstantiation(null, true);
                return null;
            }
            logger ??= ConsoleLogger.Instance;
            var instantiator = GetDefaultInstantiator(logger);
            if (instantiator == null)
            {
                logger.Error($"{GetType().Name}.{nameof(GetDefaultInstantiator)} returned null.");
                return null;
            }
            var sceneInstance = await Importer.InstantiateMainSceneAsync(instantiator);
            CurrentSceneId = sceneInstance != null ? Importer.DefaultSceneIndex : null;
            PostInstantiation(sceneInstance, sceneInstance != null);
            return sceneInstance;
        }

        [Obsolete("InstantiateScene has been renamed to InstantiateSceneAsync. (UnityUpgradable) -> InstantiateSceneAsync(*)", true)]
        public Task<ISceneInstance> InstantiateScene(int sceneIndex, ICodeLogger logger = null)
            => InstantiateSceneAsync(sceneIndex, logger);

        /// <summary>
        /// Creates an instance of the scene specified by the scene index.
        /// </summary>
        /// <param name="sceneIndex">Index of the scene to be instantiated</param>
        /// <param name="logger">Custom logger for reporting messages. Defaults to the shared <see cref="Unity.Cloud.Gltfast.Logging.ConsoleLogger.Instance"/> (writes to Unity's Console) when <c>null</c> is passed. Pass <see cref="Unity.Cloud.Gltfast.Logging.NullLogger.Instance"/> (or <c>new NullLogger()</c>) to suppress all output.</param>
        /// <returns>The instantiated scene, or null if nothing was instantiated.</returns>
        /// <remarks>An override that does not call a base overload has to set <see cref="CurrentSceneId"/> and then call <see cref="PostInstantiation"/> itself.</remarks>
        public virtual async Task<ISceneInstance> InstantiateSceneAsync(int sceneIndex, ICodeLogger logger = null)
        {
            if (Importer == null) return null;
            logger ??= ConsoleLogger.Instance;
            var instantiator = GetDefaultInstantiator(logger);
            if (instantiator == null)
            {
                logger.Error($"{GetType().Name}.{nameof(GetDefaultInstantiator)} returned null.");
                return null;
            }
            var sceneInstance = await Importer.InstantiateSceneAsync(instantiator, sceneIndex);
            CurrentSceneId = sceneInstance != null ? sceneIndex : null;
            PostInstantiation(sceneInstance, sceneInstance != null);
            return sceneInstance;
        }

        /// <summary>
        /// Removes previously instantiated scene(s)
        /// </summary>
        public abstract void ClearScenes();

        /// <summary>
        /// Returns an imported glTF material.
        /// Note: Asset has to have finished loading before!
        /// </summary>
        /// <param name="index">Index of material in glTF file.</param>
        /// <returns>glTF material if it was loaded successfully and index is correct, null otherwise.</returns>
        public Material GetMaterial(int index = 0)
        {
            return Importer?.GetMaterial(index);
        }

        /// <summary>
        /// Number of scenes loaded
        /// </summary>
        public int SceneCount => Importer?.SceneCount ?? 0;

        /// <summary>
        /// Array of scenes' names (entries can be null, if not specified)
        /// </summary>
        public string[] SceneNames
        {
            get
            {
                if (Importer != null && Importer.SceneCount > 0)
                {
                    var names = new string[Importer.SceneCount];
                    for (int i = 0; i < names.Length; i++)
                    {
                        names[i] = Importer.GetSceneName(i);
                    }
                    return names;
                }
                return null;
            }
        }

        /// <summary>
        /// Returns an instance of the default instantiator
        /// </summary>
        /// <param name="logger">Custom logger to use with the instantiator</param>
        /// <returns>Default instantiator instance</returns>
        protected abstract IInstantiator<ISceneInstance> GetDefaultInstantiator(ICodeLogger logger);

        /// <summary>
        /// True when the glTF loaded successfully but defines no main scene, which per glTF specification
        /// instantiates nothing and is not an error.
        /// </summary>
        // DefaultSceneIndex additionally rejects a negative index, so it disagrees with this on
        // `"scene": -1` — an invalid index that GltfImport treats as an error, not an empty scene.
        protected bool LoadedWithoutMainScene =>
            Importer != null && Importer.LoadingDone
            && !Importer.LoadingError && !Importer.Root.Scene.HasValue;

        /// <summary>
        /// Callback that is called after instantiation
        /// </summary>
        /// <param name="sceneInstance">The instantiated scene, or null if nothing was instantiated.</param>
        /// <param name="success">True if instantiation was successful, including a glTF that defines no main scene</param>
        /// <remarks><see cref="CurrentSceneId"/> already reports the instantiated scene when this is called.</remarks>
        protected virtual void PostInstantiation(ISceneInstance sceneInstance, bool success) { }

        /// <summary>
        /// Releases previously allocated resources.
        /// </summary>
        // ReSharper disable once MemberCanBePrivate.Global
        public void Dispose()
        {
            if (Importer != null)
            {
                Importer.Dispose();
                Importer = null;
            }
        }

        /// <summary>
        /// Called before GameObject is destroyed
        /// </summary>
        protected virtual void OnDestroy()
        {
            Dispose();
        }
    }
}
