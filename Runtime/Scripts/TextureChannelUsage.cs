// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using Unity.Cloud.Gltfast.Objects;
#if UNITY_6000_7_OR_NEWER
using System.Text.Json;
#else
using Unity.Cloud.Gltfast.Text.Json;
#endif

namespace Unity.Cloud.Gltfast
{
    static class TextureChannelUsage
    {
        internal static TextureChannels[] GetTextureChannels(Root root)
        {
            var channels = new TextureChannels[root.Textures.Count];
            if (root.Materials != null)
            {
                foreach (var material in root.Materials)
                {
                    AddMaterial(channels, material);
                }
            }

            for (var i = 0; i < channels.Length; i++)
            {
                if (channels[i] == TextureChannels.None)
                {
                    channels[i] = TextureChannels.Rgba;
                }
            }

            return channels;
        }

        static void AddMaterial(TextureChannels[] channels, Material material)
        {
            var color = material.AlphaMode == AlphaMode.Opaque ? TextureChannels.Rgb : TextureChannels.Rgba;
            Add(channels, material.PbrMetallicRoughness?.BaseColorTexture, color);
            Add(
                channels,
                material.PbrMetallicRoughness?.MetallicRoughnessTexture,
                TextureChannels.Green | TextureChannels.Blue
            );
            Add(channels, material.NormalTexture, TextureChannels.Rgb);
            Add(channels, material.OcclusionTexture, TextureChannels.Red);
            Add(channels, material.EmissiveTexture, TextureChannels.Rgb);

            var extensions = material.Extensions;
            if (extensions == null)
            {
                return;
            }

            Add(channels, extensions.PbrSpecularGlossiness?.DiffuseTexture, color);
            Add(channels, extensions.PbrSpecularGlossiness?.SpecularGlossinessTexture, TextureChannels.Rgba);
            Add(channels, extensions.Transmission?.TransmissionTexture, TextureChannels.Red);
            Add(channels, extensions.Clearcoat?.ClearcoatTexture, TextureChannels.Red);
            Add(channels, extensions.Clearcoat?.ClearcoatRoughnessTexture, TextureChannels.Green);
            Add(channels, extensions.Clearcoat?.ClearcoatNormalTexture, TextureChannels.Rgb);
            Add(channels, extensions.Sheen?.SheenColorTexture, TextureChannels.Rgb);
            Add(channels, extensions.Sheen?.SheenRoughnessTexture, TextureChannels.Alpha);
            Add(channels, extensions.Specular?.SpecularTexture, TextureChannels.Alpha);
            Add(channels, extensions.Specular?.SpecularColorTexture, TextureChannels.Rgb);

            if (extensions.ExtensionData != null)
            {
                foreach (var extension in extensions.ExtensionData.Values)
                {
                    AddUnmodeledReferences(channels, extension);
                }
            }
        }

        static void Add(TextureChannels[] channels, TextureInfo textureInfo, TextureChannels read)
        {
            if (textureInfo?.Index is { } index && index >= 0 && index < channels.Length)
            {
                channels[index] |= read;
            }
        }

        static void AddUnmodeledReferences(TextureChannels[] channels, JsonElement element)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    if (element.TryGetProperty("index", out var index)
                        && index.ValueKind == JsonValueKind.Number
                        && index.TryGetInt32(out var textureIndex)
                        && textureIndex >= 0
                        && textureIndex < channels.Length)
                    {
                        channels[textureIndex] = TextureChannels.Rgba;
                    }

                    foreach (var property in element.EnumerateObject())
                    {
                        AddUnmodeledReferences(channels, property.Value);
                    }
                    break;
                case JsonValueKind.Array:
                    foreach (var item in element.EnumerateArray())
                    {
                        AddUnmodeledReferences(channels, item);
                    }
                    break;
            }
        }
    }
}
