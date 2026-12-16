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
    /// Node extensions
    /// </summary>
    [MovedFrom(true, sourceNamespace: "GLTFast.Schema", sourceAssembly: "glTFast")]
    public class NodeExtensions : AdditionalPropertyContainer
    {
        /// <inheritdoc cref="Objects.MeshGpuInstancing"/>
        [JsonPropertyName("EXT_mesh_gpu_instancing")]
        public MeshGpuInstancing MeshGpuInstancing { get; set; }

        /// <inheritdoc cref="Objects.LightsPunctual"/>
        [JsonPropertyName("KHR_lights_punctual")]
        public NodeLightsPunctual LightsPunctual { get; set; }
    }
}
