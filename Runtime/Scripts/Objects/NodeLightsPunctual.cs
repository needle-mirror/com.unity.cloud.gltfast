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
    /// Assigns a light to a node
    /// </summary>
    [MovedFrom(true, sourceNamespace: "GLTFast.Schema", sourceAssembly: "glTFast")]
    public class NodeLightsPunctual
    {

        /// <summary>
        /// Light index
        /// </summary>
        [JsonPropertyName("light")]
        public int? Light { get; set; }
    }
}
