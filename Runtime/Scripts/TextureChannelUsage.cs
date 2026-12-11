// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using GLTFast.Schema;

namespace GLTFast
{
    static class TextureChannelUsage
    {
        internal static TextureChannels[] GetTextureChannels(RootBase root)
        {
            var channels = new TextureChannels[root.Textures.Count];
            if (UsesUnmodeledMaterialExtension(root))
            {
                for (var i = 0; i < channels.Length; i++)
                {
                    channels[i] = TextureChannels.Rgba;
                }

                return channels;
            }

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

        static bool UsesUnmodeledMaterialExtension(RootBase root)
        {
            if (root.extensionsUsed == null)
            {
                return false;
            }

            foreach (var extension in root.extensionsUsed)
            {
                if (extension != null && extension.Contains("_materials_") && !IsModeledMaterialExtension(extension))
                {
                    return true;
                }
            }

            return false;
        }

        static bool IsModeledMaterialExtension(string extension)
        {
            return extension is ExtensionName.MaterialsPbrSpecularGlossiness
                or ExtensionName.MaterialsTransmission
                or ExtensionName.MaterialsUnlit
                or ExtensionName.MaterialsClearcoat
                or ExtensionName.MaterialsIor
                or ExtensionName.MaterialsSheen
                or ExtensionName.MaterialsSpecular
                or ExtensionName.MaterialsVariants;
        }

        static void AddMaterial(TextureChannels[] channels, MaterialBase material)
        {
            var color = IsOpaque(material) ? TextureChannels.Rgb : TextureChannels.Rgba;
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

            Add(channels, extensions.KHR_materials_pbrSpecularGlossiness?.diffuseTexture, color);
            Add(
                channels,
                extensions.KHR_materials_pbrSpecularGlossiness?.specularGlossinessTexture,
                TextureChannels.Rgba
            );
            Add(channels, extensions.KHR_materials_transmission?.transmissionTexture, TextureChannels.Red);
            Add(channels, extensions.KHR_materials_clearcoat?.clearcoatTexture, TextureChannels.Red);
            Add(channels, extensions.KHR_materials_clearcoat?.clearcoatRoughnessTexture, TextureChannels.Green);
            Add(channels, extensions.KHR_materials_clearcoat?.clearcoatNormalTexture, TextureChannels.Rgb);
            Add(channels, extensions.KHR_materials_sheen?.sheenColorTexture, TextureChannels.Rgb);
            Add(channels, extensions.KHR_materials_sheen?.sheenRoughnessTexture, TextureChannels.Alpha);
            Add(channels, extensions.KHR_materials_specular?.specularTexture, TextureChannels.Alpha);
            Add(channels, extensions.KHR_materials_specular?.specularColorTexture, TextureChannels.Rgb);
        }

        static bool IsOpaque(MaterialBase material)
        {
#pragma warning disable CS0618 // Type or member is obsolete
            var alphaMode = material.alphaMode;
#pragma warning restore CS0618 // Type or member is obsolete
            return alphaMode == null
                ? material.GetAlphaMode() == MaterialBase.AlphaMode.Opaque
                : string.Equals(alphaMode, "OPAQUE", StringComparison.OrdinalIgnoreCase);
        }

        static void Add(TextureChannels[] channels, TextureInfoBase textureInfo, TextureChannels read)
        {
            if (textureInfo is { index: >= 0 } && textureInfo.index < channels.Length)
            {
                channels[textureInfo.index] |= read;
            }
        }
    }
}
