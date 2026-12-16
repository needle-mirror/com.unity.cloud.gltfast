// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// Color channels of an image that the glTF asset's materials read.
    /// </summary>
    /// <remarks>
    /// glTFast never passes <see cref="None"/> to an <see cref="ITextureImageLoader"/>. When it cannot tell which
    /// channels are read, it passes <see cref="Rgba"/>.
    /// </remarks>
    /// <seealso cref="ITextureImageLoader"/>
    [Flags]
    public enum TextureChannels
    {
        /// <summary>No channel is read.</summary>
        None = 0,
        /// <summary>The red channel is read.</summary>
        Red = 1,
        /// <summary>The green channel is read.</summary>
        Green = 2,
        /// <summary>The blue channel is read.</summary>
        Blue = 4,
        /// <summary>The alpha channel is read.</summary>
        Alpha = 8,
        /// <summary>The red, green and blue channels are read.</summary>
        Rgb = Red | Green | Blue,
        /// <summary>All four channels are read.</summary>
        Rgba = Red | Green | Blue | Alpha,
    }
}
