// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0


namespace Unity.Cloud.Gltfast.Documentation.Examples
{
    #region NodeExtrasImport
    using System;
    using System.Threading.Tasks;
    using Unity.Cloud.Gltfast;
    using Unity.Cloud.Gltfast.Metadata;
    using Unity.Cloud.Gltfast.Objects;
    using UnityEngine;

    class NodeExtrasImport : MonoBehaviour
    {
        // Path to the glTF asset to be imported.
        public string uri;

        GltfImport m_GltfImport;

        async void Start()
        {
            try
            {
                m_GltfImport = new GltfImport();

                // Has to be called before loading starts.
                new NodeExtrasAddonInstance().Inject(m_GltfImport);

                await m_GltfImport.LoadAsync(uri);
                await m_GltfImport.InstantiateMainSceneAsync(transform);

                ReadPartNumbers();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        void OnDestroy()
        {
            // Releases the imported meshes, textures and materials, which destroying the
            // instantiated GameObjects does not.
            m_GltfImport?.Dispose();
        }

        void ReadPartNumbers()
        {
            foreach (var nodeExtras in GetComponentsInChildren<GltfNodeExtras>(true))
            {
                var extras = nodeExtras.Extras;

                // A non-object extras has no properties. Read it via RawValue instead.
                if (extras.Kind != ValueKind.Object)
                    continue;

                if (extras.TryGetValue("partNumber", out string partNumber))
                    Debug.Log($"{nodeExtras.name}: {partNumber}", nodeExtras);
            }
        }
    }
    #endregion
}
