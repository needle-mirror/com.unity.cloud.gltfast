// SPDX-FileCopyrightText: 2023 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

#if UNITY_6000_7_OR_NEWER
using System.Text.Json.Serialization;
#else
using Unity.Cloud.Gltfast.Text.Json.Serialization;
#endif
using UnityEngine.Scripting.APIUpdating;

namespace Unity.Cloud.Gltfast.Objects
{
    /// <summary>
    /// glTF root extensions
    /// </summary>
    [MovedFrom(true, sourceNamespace: "GLTFast.Schema", sourceAssembly: "glTFast")]
    public class RootExtensions : AdditionalPropertyContainer
    {
        /// <inheritdoc cref="Objects.LightsPunctual"/>
        [JsonPropertyName("KHR_lights_punctual")]
        public LightsPunctual LightsPunctual { get; set; }

        /// <inheritdoc cref="MaterialsVariantsRootExtension"/>
        [JsonPropertyName("KHR_materials_variants")]
        public MaterialsVariantsRootExtension MaterialsVariants { get; set; }
    }
}
