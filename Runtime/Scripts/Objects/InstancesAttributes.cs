// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
#if UNITY_6000_7_OR_NEWER
using System.Text.Json.Serialization;
#else
using Unity.Cloud.Gltfast.Text.Json.Serialization;
#endif

namespace Unity.Cloud.Gltfast.Objects
{
    /// <summary>
    /// Per-instance attributes collection
    /// </summary>
    public class InstancesAttributes
    {
        /// <summary>
        /// Instance positions accessor index
        /// </summary>
        [JsonPropertyName("TRANSLATION")]
        public int? Translation { get; set; }

        /// <summary>
        /// Instance rotations accessor index
        /// </summary>
        [JsonPropertyName("ROTATION")]
        public int? Rotation { get; set; }

        /// <summary>
        /// Instance scales accessor index
        /// </summary>
        [JsonPropertyName("SCALE")]
        public int? Scale { get; set; }
    }
}
