// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Diagnostics;

namespace Unity.Cloud.Gltfast.Objects
{
    /// <summary>
    /// JSON pointer to a property of the
    /// <a href="https://github.com/KhronosGroup/glTF/blob/main/specification/2.0/ObjectModel.adoc">glTF asset object model</a>,
    /// parsed into the <see cref="ObjectModelPointerTemplate"/> it matches plus its indices.
    /// </summary>
    /// <remarks>
    /// Matching is syntactic only. An index is not checked against the length of the array it points into.
    /// The default value is the <see cref="ObjectModelPointerTemplate.Unknown"/> pointer.
    /// </remarks>
    [DebuggerDisplay("{ToString(),nq}")]
    readonly struct ObjectModelPointer : IEquatable<ObjectModelPointer>
    {
        /// <summary>
        /// Template the pointer matches, or <see cref="ObjectModelPointerTemplate.Unknown"/>.
        /// </summary>
        public ObjectModelPointerTemplate Template { get; }

        /// <summary>
        /// Index in place of the template's first placeholder.
        /// </summary>
        public int Index { get; }

        /// <summary>
        /// Index in place of the template's second placeholder, an element of an array-typed property
        /// (<c>[]</c> in the template), or zero if it has none.
        /// </summary>
        public int ElementIndex { get; }

        /// <summary>
        /// Creates a pointer from a template and its indices.
        /// </summary>
        /// <param name="template">Template the pointer matches.</param>
        /// <param name="index">Index in place of the template's first placeholder.</param>
        /// <param name="elementIndex">Index in place of the template's second placeholder. Zero if it has none.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="template"/> is <see cref="ObjectModelPointerTemplate.Unknown"/> or undefined, an index is
        /// negative, or <paramref name="elementIndex"/> is not zero for a template with a single placeholder.
        /// </exception>
        public ObjectModelPointer(ObjectModelPointerTemplate template, int index, int elementIndex = 0)
        {
            if (!ObjectModelPointerTemplates.IsDefined(template))
            {
                throw new ArgumentOutOfRangeException(nameof(template), template, null);
            }

            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, null);
            }

            if (elementIndex < 0
                || (elementIndex != 0 && ObjectModelPointerTemplates.GetIndexCount(template) < 2))
            {
                throw new ArgumentOutOfRangeException(nameof(elementIndex), elementIndex, null);
            }

            Template = template;
            Index = index;
            ElementIndex = elementIndex;
        }

        /// <summary>
        /// Parses a JSON pointer.
        /// </summary>
        /// <param name="pointer">The pointer, as unescaped JSON string. Null is treated as empty.</param>
        /// <returns>
        /// The pointer, or the <see cref="ObjectModelPointerTemplate.Unknown"/> pointer if it matches no template.
        /// </returns>
        public static ObjectModelPointer Parse(ReadOnlySpan<char> pointer)
        {
            return ObjectModelPointerTemplates.TryMatch(pointer, out var template, out var index, out var elementIndex)
                ? new ObjectModelPointer(template, index, elementIndex)
                : default;
        }

        /// <inheritdoc />
        public bool Equals(ObjectModelPointer other)
        {
            return Template == other.Template
                && Index == other.Index
                && ElementIndex == other.ElementIndex;
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return obj is ObjectModelPointer other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(Template, Index, ElementIndex);
        }

        /// <summary>
        /// Returns the JSON pointer.
        /// </summary>
        /// <returns>
        /// The pointer, or an empty string for the <see cref="ObjectModelPointerTemplate.Unknown"/> pointer.
        /// </returns>
        public override string ToString()
        {
            if (Template == ObjectModelPointerTemplate.Unknown)
            {
                return string.Empty;
            }

            Span<char> buffer = stackalloc char[ObjectModelPointerTemplates.MaxLength];
            var length = ObjectModelPointerTemplates.Format(Template, Index, ElementIndex, buffer);
            return new string(buffer[..length]);
        }

        public static bool operator ==(ObjectModelPointer lhs, ObjectModelPointer rhs) => lhs.Equals(rhs);

        public static bool operator !=(ObjectModelPointer lhs, ObjectModelPointer rhs) => !lhs.Equals(rhs);
    }
}
