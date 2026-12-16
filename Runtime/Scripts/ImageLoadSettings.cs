// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// Settings glTFast passes to an <see cref="ITextureImageLoader"/> for one image load.
    /// </summary>
    /// <remarks>
    /// The <see langword="default"/> value has <see cref="Channels"/> set to <see cref="TextureChannels.None"/>,
    /// which glTFast never passes.
    /// </remarks>
    public readonly struct ImageLoadSettings
    {
        /// <summary>
        /// If true, the texture being created is in linear space. If false, it is in sRGB space.
        /// </summary>
        public bool Linear { get; }

        /// <summary>
        /// If true, the resulting texture should remain readable
        /// (<see cref="UnityEngine.Texture2D.isReadable"/>).
        /// </summary>
        public bool Readable { get; }

        /// <summary>
        /// If true, mipmap levels should get generated.
        /// </summary>
        public bool GenerateMipMaps { get; }

        /// <summary>
        /// The channels of the image that the glTF asset's materials read, as the glTF specification defines for
        /// each material texture slot.
        /// </summary>
        /// <remarks>
        /// When several textures share one load of the image, it is the union over all of them. It is
        /// <see cref="TextureChannels.Rgba"/> when glTFast cannot tell, for example for a texture no material uses.
        /// A loader may use it to choose a smaller storage format.
        /// </remarks>
        public TextureChannels Channels { get; }

        /// <summary>
        /// Creates image load settings.
        /// </summary>
        /// <param name="linear">If true, the texture being created is in linear space. If false, it is in sRGB
        /// space.</param>
        /// <param name="readable">If true, the resulting texture should remain readable.</param>
        /// <param name="generateMipMaps">If true, mipmap levels should get generated.</param>
        /// <param name="channels">The channels of the image that the glTF asset's materials read.</param>
        public ImageLoadSettings(bool linear, bool readable, bool generateMipMaps, TextureChannels channels)
        {
            Linear = linear;
            Readable = readable;
            GenerateMipMaps = generateMipMaps;
            Channels = channels;
        }
    }
}
