// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Globalization;

namespace Unity.Cloud.Gltfast.Objects
{
    enum ObjectModelCollection
    {
        Cameras,
        Lights,
        Materials,
        Nodes,
        Shapes,
    }

    enum ObjectModelValueType
    {
        Bool,
        Float,
        Float2,
        Float3,
        Float4,
        FloatArray,
    }

    static class ObjectModelPointerTemplates
    {
        static readonly (string pattern, ObjectModelCollection collection, ObjectModelValueType valueType)[] k_Templates =
        {
            ("/cameras/{}/orthographic/xmag", ObjectModelCollection.Cameras, ObjectModelValueType.Float),
            ("/cameras/{}/orthographic/ymag", ObjectModelCollection.Cameras, ObjectModelValueType.Float),
            ("/cameras/{}/orthographic/zfar", ObjectModelCollection.Cameras, ObjectModelValueType.Float),
            ("/cameras/{}/orthographic/znear", ObjectModelCollection.Cameras, ObjectModelValueType.Float),
            ("/cameras/{}/perspective/aspectRatio", ObjectModelCollection.Cameras, ObjectModelValueType.Float),
            ("/cameras/{}/perspective/yfov", ObjectModelCollection.Cameras, ObjectModelValueType.Float),
            ("/cameras/{}/perspective/zfar", ObjectModelCollection.Cameras, ObjectModelValueType.Float),
            ("/cameras/{}/perspective/znear", ObjectModelCollection.Cameras, ObjectModelValueType.Float),
            ("/materials/{}/alphaCutoff", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/emissiveFactor", ObjectModelCollection.Materials, ObjectModelValueType.Float3),
            ("/materials/{}/emissiveStrength", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/normalTexture/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/occlusionTexture/strength", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/pbrMetallicRoughness/baseColorFactor", ObjectModelCollection.Materials, ObjectModelValueType.Float4),
            ("/materials/{}/pbrMetallicRoughness/metallicFactor", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/pbrMetallicRoughness/roughnessFactor", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/emissiveTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/emissiveTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/emissiveTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/normalTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/normalTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/normalTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/occlusionTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/occlusionTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/occlusionTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/pbrMetallicRoughness/baseColorTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/pbrMetallicRoughness/baseColorTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/pbrMetallicRoughness/baseColorTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/pbrMetallicRoughness/metallicRoughnessTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/pbrMetallicRoughness/metallicRoughnessTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/pbrMetallicRoughness/metallicRoughnessTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_clearcoat/clearcoatFactor", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_clearcoat/clearcoatNormalTexture/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_clearcoat/clearcoatRoughnessFactor", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_clearcoat/clearcoatNormalTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_clearcoat/clearcoatNormalTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_clearcoat/clearcoatNormalTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_clearcoat/clearcoatRoughnessTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_clearcoat/clearcoatRoughnessTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_clearcoat/clearcoatRoughnessTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_clearcoat/clearcoatTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_clearcoat/clearcoatTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_clearcoat/clearcoatTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_ior/ior", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_sheen/sheenColorFactor", ObjectModelCollection.Materials, ObjectModelValueType.Float3),
            ("/materials/{}/extensions/KHR_materials_sheen/sheenRoughnessFactor", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_sheen/sheenColorTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_sheen/sheenColorTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_sheen/sheenColorTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_sheen/sheenRoughnessTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_sheen/sheenRoughnessTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_sheen/sheenRoughnessTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_specular/specularColorFactor", ObjectModelCollection.Materials, ObjectModelValueType.Float3),
            ("/materials/{}/extensions/KHR_materials_specular/specularFactor", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_specular/specularColorTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_specular/specularColorTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_specular/specularColorTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_specular/specularTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_specular/specularTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_specular/specularTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_transmission/transmissionFactor", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_transmission/transmissionTexture/extensions/KHR_texture_transform/offset", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/materials/{}/extensions/KHR_materials_transmission/transmissionTexture/extensions/KHR_texture_transform/rotation", ObjectModelCollection.Materials, ObjectModelValueType.Float),
            ("/materials/{}/extensions/KHR_materials_transmission/transmissionTexture/extensions/KHR_texture_transform/scale", ObjectModelCollection.Materials, ObjectModelValueType.Float2),
            ("/nodes/{}/boundingVolume/rotation", ObjectModelCollection.Nodes, ObjectModelValueType.Float4),
            ("/nodes/{}/boundingVolume/scale", ObjectModelCollection.Nodes, ObjectModelValueType.Float3),
            ("/nodes/{}/boundingVolume/translation", ObjectModelCollection.Nodes, ObjectModelValueType.Float3),
            ("/nodes/{}/rotation", ObjectModelCollection.Nodes, ObjectModelValueType.Float4),
            ("/nodes/{}/scale", ObjectModelCollection.Nodes, ObjectModelValueType.Float3),
            ("/nodes/{}/translation", ObjectModelCollection.Nodes, ObjectModelValueType.Float3),
            ("/nodes/{}/visible", ObjectModelCollection.Nodes, ObjectModelValueType.Bool),
            ("/nodes/{}/weights", ObjectModelCollection.Nodes, ObjectModelValueType.FloatArray),
            ("/nodes/{}/weights/[]", ObjectModelCollection.Nodes, ObjectModelValueType.Float),
            ("/shapes/{}/box/size", ObjectModelCollection.Shapes, ObjectModelValueType.Float3),
            ("/shapes/{}/capsule/height", ObjectModelCollection.Shapes, ObjectModelValueType.Float),
            ("/shapes/{}/capsule/radiusBottom", ObjectModelCollection.Shapes, ObjectModelValueType.Float),
            ("/shapes/{}/capsule/radiusTop", ObjectModelCollection.Shapes, ObjectModelValueType.Float),
            ("/shapes/{}/cylinder/height", ObjectModelCollection.Shapes, ObjectModelValueType.Float),
            ("/shapes/{}/cylinder/radiusBottom", ObjectModelCollection.Shapes, ObjectModelValueType.Float),
            ("/shapes/{}/cylinder/radiusTop", ObjectModelCollection.Shapes, ObjectModelValueType.Float),
            ("/shapes/{}/plane/sizeX", ObjectModelCollection.Shapes, ObjectModelValueType.Float),
            ("/shapes/{}/plane/sizeZ", ObjectModelCollection.Shapes, ObjectModelValueType.Float),
            ("/shapes/{}/sphere/radius", ObjectModelCollection.Shapes, ObjectModelValueType.Float),
            ("/extensions/KHR_lights_punctual/lights/{}/color", ObjectModelCollection.Lights, ObjectModelValueType.Float3),
            ("/extensions/KHR_lights_punctual/lights/{}/intensity", ObjectModelCollection.Lights, ObjectModelValueType.Float),
            ("/extensions/KHR_lights_punctual/lights/{}/range", ObjectModelCollection.Lights, ObjectModelValueType.Float),
            ("/extensions/KHR_lights_punctual/lights/{}/spot/innerConeAngle", ObjectModelCollection.Lights, ObjectModelValueType.Float),
            ("/extensions/KHR_lights_punctual/lights/{}/spot/outerConeAngle", ObjectModelCollection.Lights, ObjectModelValueType.Float),
        };

        static readonly Segments[] k_Segments;
        static readonly Group[] k_Groups;

        internal static int Count => k_Templates.Length;

        internal static int MaxLength { get; }

        static ObjectModelPointerTemplates()
        {
            BuildLookup(out k_Segments, out k_Groups, out var maxLength);
            MaxLength = maxLength;
        }

        internal static void BuildLookup(
            out Segments[] segments,
            out Group[] groups,
            out int maxLength
            )
        {
            segments = new Segments[k_Templates.Length];
            maxLength = 0;
            for (var i = 0; i < k_Templates.Length; i++)
            {
                segments[i] = new Segments(k_Templates[i].pattern);
                maxLength = Math.Max(maxLength, segments[i].SegmentMaxLength);
            }

            groups = GroupByPrefix(segments);
        }

        internal static string GetPattern(ObjectModelPointerTemplate template) =>
            k_Templates[(int)template - 1].pattern;

        internal static ObjectModelCollection GetCollection(ObjectModelPointerTemplate template) =>
            k_Templates[(int)template - 1].collection;

        internal static ObjectModelValueType GetValueType(ObjectModelPointerTemplate template) =>
            k_Templates[(int)template - 1].valueType;

        internal static int GetIndexCount(ObjectModelPointerTemplate template) =>
            k_Segments[(int)template - 1].IndexCount;

        internal static bool IsDefined(ObjectModelPointerTemplate template) =>
            template > ObjectModelPointerTemplate.Unknown && (int)template <= k_Templates.Length;

        internal static bool TryMatch(
            ReadOnlySpan<char> pointer,
            out ObjectModelPointerTemplate template,
            out int index,
            out int elementIndex
            )
        {
            foreach (var group in k_Groups)
            {
                if (!pointer.StartsWith(group.Prefix, StringComparison.Ordinal))
                {
                    continue;
                }

                var rest = pointer[group.Prefix.Length..];
                if (!TryReadIndex(ref rest, out index))
                {
                    continue;
                }

                for (var i = group.Start; i < group.Start + group.TemplateCount; i++)
                {
                    if (k_Segments[i].TryMatchRest(rest, out elementIndex))
                    {
                        template = (ObjectModelPointerTemplate)(i + 1);
                        return true;
                    }
                }
            }

            template = ObjectModelPointerTemplate.Unknown;
            index = 0;
            elementIndex = 0;
            return false;
        }

        internal static int Format(
            ObjectModelPointerTemplate template,
            int index,
            int elementIndex,
            Span<char> destination
            )
        {
            return k_Segments[(int)template - 1].SegmentFormat(index, elementIndex, destination);
        }

        static Group[] GroupByPrefix(Segments[] segments)
        {
            var groupCount = 0;
            for (var i = 0; i < segments.Length; i++)
            {
                if (i == 0 || !segments[i].SharesPrefixWith(segments[i - 1]))
                {
                    groupCount++;
                }
            }

            var groups = new Group[groupCount];
            var group = -1;
            for (var i = 0; i < segments.Length; i++)
            {
                if (i == 0 || !segments[i].SharesPrefixWith(segments[i - 1]))
                {
                    groups[++group] = new Group(segments[i].Prefix, i);
                }

                groups[group].TemplateCount++;
            }

            return groups;
        }

        static bool TryReadIndex(ref ReadOnlySpan<char> span, out int index)
        {
            index = 0;
            var length = 0;
            while (length < span.Length && span[length] != '/')
            {
                var digit = span[length] - '0';
                if ((uint)digit > 9 || index > (int.MaxValue - digit) / 10 || (length == 1 && index == 0))
                {
                    return false;
                }

                index = index * 10 + digit;
                length++;
            }

            span = span[length..];
            return length > 0;
        }

        internal readonly struct Segments
        {
            const int k_PlaceholderLength = 2;
            const int k_MaxIndexLength = 10;

            public readonly string Prefix;
            public readonly string Infix;
            public readonly string Suffix;
            public readonly int IndexCount;

            public Segments(string pattern)
            {
                var first = IndexOfPlaceholder(pattern, 0);
                var second = IndexOfPlaceholder(pattern, first + k_PlaceholderLength);
                Prefix = pattern[..first];
                if (second < 0)
                {
                    IndexCount = 1;
                    Infix = string.Empty;
                    Suffix = pattern[(first + k_PlaceholderLength)..];
                }
                else
                {
                    IndexCount = 2;
                    Infix = pattern[(first + k_PlaceholderLength)..second];
                    Suffix = pattern[(second + k_PlaceholderLength)..];
                }
            }

            public int SegmentMaxLength =>
                Prefix.Length + Infix.Length + Suffix.Length + IndexCount * k_MaxIndexLength;

            public bool SharesPrefixWith(Segments other) =>
                string.Equals(Prefix, other.Prefix, StringComparison.Ordinal);

            public bool TryMatchRest(ReadOnlySpan<char> rest, out int elementIndex)
            {
                elementIndex = 0;
                if (IndexCount == 1)
                {
                    return rest.SequenceEqual(Suffix);
                }

                if (!rest.StartsWith(Infix, StringComparison.Ordinal))
                {
                    return false;
                }

                rest = rest[Infix.Length..];
                return TryReadIndex(ref rest, out elementIndex) && rest.SequenceEqual(Suffix);
            }

            public int SegmentFormat(int index, int elementIndex, Span<char> destination)
            {
                var written = Write(Prefix, destination);
                written += WriteIndex(index, destination[written..]);
                if (IndexCount == 2)
                {
                    written += Write(Infix, destination[written..]);
                    written += WriteIndex(elementIndex, destination[written..]);
                }

                written += Write(Suffix, destination[written..]);
                return written;
            }

            static int IndexOfPlaceholder(string pattern, int start)
            {
                for (var i = start; i < pattern.Length - 1; i++)
                {
                    if ((pattern[i] == '{' && pattern[i + 1] == '}') || (pattern[i] == '[' && pattern[i + 1] == ']'))
                    {
                        return i;
                    }
                }

                return -1;
            }

            static int Write(string text, Span<char> destination)
            {
                text.AsSpan().CopyTo(destination);
                return text.Length;
            }

            static int WriteIndex(int index, Span<char> destination)
            {
                index.TryFormat(destination, out var written, provider: CultureInfo.InvariantCulture);
                return written;
            }
        }

        internal struct Group
        {
            public readonly string Prefix;
            public readonly int Start;
            public int TemplateCount;

            public Group(string prefix, int start)
            {
                Prefix = prefix;
                Start = start;
                TemplateCount = 0;
            }
        }
    }
}
