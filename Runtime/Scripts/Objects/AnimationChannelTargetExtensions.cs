// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

#if UNITY_ANIMATION || GLTFAST_ANIMATION

#if UNITY_6000_7_OR_NEWER
using System.Text.Json.Serialization;
#else
using Unity.Cloud.Gltfast.Text.Json.Serialization;
#endif

namespace Unity.Cloud.Gltfast.Objects
{
    /// <summary>
    /// Animation channel target extensions.
    /// </summary>
    public class AnimationChannelTargetExtensions : AdditionalPropertyContainer
    {
        /// <inheritdoc cref="Objects.AnimationPointer"/>
        [JsonPropertyName("KHR_animation_pointer")]
        public AnimationPointer AnimationPointer { get; set; }
    }
}
#endif // UNITY_ANIMATION || GLTFAST_ANIMATION
