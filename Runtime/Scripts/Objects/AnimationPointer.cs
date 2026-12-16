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
    /// Extension
    /// <a href="https://github.com/KhronosGroup/glTF/tree/main/extensions/2.0/Khronos/KHR_animation_pointer">KHR_animation_pointer</a>,
    /// which targets an animation channel at the property a JSON pointer names.
    /// </summary>
    public class AnimationPointer
    {
        /// <summary>
        /// JSON pointer to the animated property of the
        /// <a href="https://github.com/KhronosGroup/glTF/blob/main/specification/2.0/ObjectModel.adoc">glTF asset object model</a>,
        /// as it appears in the glTF JSON.
        /// </summary>
        [JsonPropertyName("pointer")]
        public string Pointer { get; set; }
    }
}
#endif // UNITY_ANIMATION || GLTFAST_ANIMATION
