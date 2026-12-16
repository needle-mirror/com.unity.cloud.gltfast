// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Buffers;
#if UNITY_6000_7_OR_NEWER
using System.Text.Json;
using System.Text.Json.Serialization;
#else
using Unity.Cloud.Gltfast.Text.Json;
using Unity.Cloud.Gltfast.Text.Json.Serialization;
#endif

namespace Unity.Cloud.Gltfast.Objects
{

    /// <summary>
    /// Converts a glTF string property to and from an <see cref="EnumOrRawValue{TEnum}"/>, keeping
    /// a string that names no <typeparamref name="TEnum"/> value as its raw UTF-8 bytes.
    /// </summary>
    /// <remarks>
    /// Derive from it for an enum-valued property of a glTF extension and name the derived type in
    /// the property's <see cref="JsonConverterAttribute"/>.
    /// </remarks>
    /// <typeparam name="TEnum">Enum the property's known values map to.</typeparam>
    public abstract class EnumOrRawValueConverter<TEnum> : JsonConverter<EnumOrRawValue<TEnum>> where TEnum : struct, Enum
    {
        const int k_MaxStackByteCount = 256;

        /// <summary>
        /// Maps a string value to an enum value.
        /// </summary>
        /// <param name="utf8Value">The string value, unescaped, as UTF-8.</param>
        /// <param name="result">The enum value, if the string names one.</param>
        /// <returns>True if <paramref name="utf8Value"/> names an enum value.</returns>
        protected abstract bool TryReadEnum(ReadOnlySpan<byte> utf8Value, out TEnum result);

        /// <summary>
        /// Maps an enum value to its string value.
        /// </summary>
        /// <param name="value">Enum value to map.</param>
        /// <returns>The string value, as UTF-8.</returns>
        protected abstract ReadOnlySpan<byte> GetUtf8(TEnum value);

        /// <inheritdoc />
        public sealed override EnumOrRawValue<TEnum> Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
            )
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException("Expected string token.");
            }

            if (TryReadEnumValue(ref reader, out var result))
            {
                return new EnumOrRawValue<TEnum>(result);
            }

            var maxByteCount = reader.HasValueSequence
                ? checked((int)reader.ValueSequence.Length)
                : reader.ValueSpan.Length;
            var buffer = new byte[maxByteCount];
            var bytesWritten = reader.CopyString(buffer);
            if (bytesWritten != maxByteCount)
            {
                Array.Resize(ref buffer, bytesWritten);
            }
            reader.Skip(); // Correctly advance past the string token
            return new EnumOrRawValue<TEnum>(buffer);
        }

        bool TryReadEnumValue(ref Utf8JsonReader reader, out TEnum result)
        {
            // Fast path: the value is a single contiguous span with no escapes.
            if (!reader.HasValueSequence && !reader.ValueIsEscaped)
            {
                return TryReadEnum(reader.ValueSpan, out result);
            }

            // Fallback: the value is split across multiple buffer segments and/or contains escape
            // sequences. Reassemble the unescaped bytes into a contiguous buffer before matching.
            var length = reader.HasValueSequence
                ? checked((int)reader.ValueSequence.Length)
                : reader.ValueSpan.Length;
            if (length > k_MaxStackByteCount)
            {
                result = default;
                return false;
            }

            Span<byte> buffer = stackalloc byte[length];
            var bytesWritten = reader.CopyString(buffer);
            return TryReadEnum(buffer[..bytesWritten], out result);
        }

        /// <inheritdoc />
        public sealed override void Write(
            Utf8JsonWriter writer,
            EnumOrRawValue<TEnum> value,
            JsonSerializerOptions options
            )
        {
            if (value.RawValue == null)
            {
                writer.WriteStringValue(GetUtf8(value.Value));
            }
            else
            {
                writer.WriteStringValue(value.RawValue);
            }
        }
    }

    class AccessorTypeValueConverter : EnumOrRawValueConverter<AccessorType>
    {
        static ReadOnlySpan<byte> k_Scalar => new byte[] { 0x53, 0x43, 0x41, 0x4C, 0x41, 0x52 };
        static ReadOnlySpan<byte> k_Vector2 => new byte[] { 0x56, 0x45, 0x43, 0x32 };
        static ReadOnlySpan<byte> k_Vector3 => new byte[] { 0x56, 0x45, 0x43, 0x33 };
        static ReadOnlySpan<byte> k_Vector4 => new byte[] { 0x56, 0x45, 0x43, 0x34 };
        static ReadOnlySpan<byte> k_Matrix2x2 => new byte[] { 0x4D, 0x41, 0x54, 0x32 };
        static ReadOnlySpan<byte> k_Matrix3x3 => new byte[] { 0x4D, 0x41, 0x54, 0x33 };
        static ReadOnlySpan<byte> k_Matrix4x4 => new byte[] { 0x4D, 0x41, 0x54, 0x34 };

        protected override bool TryReadEnum(ReadOnlySpan<byte> utf8Value, out AccessorType result)
        {
            if (utf8Value.SequenceEqual(k_Scalar)) { result = AccessorType.Scalar; return true; }
            if (utf8Value.SequenceEqual(k_Vector2)) { result = AccessorType.Vector2; return true; }
            if (utf8Value.SequenceEqual(k_Vector3)) { result = AccessorType.Vector3; return true; }
            if (utf8Value.SequenceEqual(k_Vector4)) { result = AccessorType.Vector4; return true; }
            if (utf8Value.SequenceEqual(k_Matrix2x2)) { result = AccessorType.Matrix2x2; return true; }
            if (utf8Value.SequenceEqual(k_Matrix3x3)) { result = AccessorType.Matrix3x3; return true; }
            if (utf8Value.SequenceEqual(k_Matrix4x4)) { result = AccessorType.Matrix4x4; return true; }

            result = default;
            return false;
        }

        protected override ReadOnlySpan<byte> GetUtf8(AccessorType value)
        {
            switch (value)
            {
                case AccessorType.Scalar: return k_Scalar;
                case AccessorType.Vector2: return k_Vector2;
                case AccessorType.Vector3: return k_Vector3;
                case AccessorType.Vector4: return k_Vector4;
                case AccessorType.Matrix2x2: return k_Matrix2x2;
                case AccessorType.Matrix3x3: return k_Matrix3x3;
                case AccessorType.Matrix4x4: return k_Matrix4x4;
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value, null);
            }
        }
    }

    class AlphaModeValueConverter : EnumOrRawValueConverter<AlphaMode>
    {
        static ReadOnlySpan<byte> k_Opaque => new byte[] { 0x4F, 0x50, 0x41, 0x51, 0x55, 0x45 };
        static ReadOnlySpan<byte> k_Mask => new byte[] { 0x4D, 0x41, 0x53, 0x4B };
        static ReadOnlySpan<byte> k_Blend => new byte[] { 0x42, 0x4C, 0x45, 0x4E, 0x44 };

        protected override bool TryReadEnum(ReadOnlySpan<byte> utf8Value, out AlphaMode result)
        {
            if (utf8Value.SequenceEqual(k_Opaque)) { result = AlphaMode.Opaque; return true; }
            if (utf8Value.SequenceEqual(k_Mask)) { result = AlphaMode.Mask; return true; }
            if (utf8Value.SequenceEqual(k_Blend)) { result = AlphaMode.Blend; return true; }

            result = default;
            return false;
        }

        protected override ReadOnlySpan<byte> GetUtf8(AlphaMode value)
        {
            switch (value)
            {
                case AlphaMode.Opaque: return k_Opaque;
                case AlphaMode.Mask: return k_Mask;
                case AlphaMode.Blend: return k_Blend;
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value, null);
            }
        }
    }

    class CameraTypeValueConverter : EnumOrRawValueConverter<CameraType>
    {
        static ReadOnlySpan<byte> k_Orthographic => new byte[] { 0x6F, 0x72, 0x74, 0x68, 0x6F, 0x67, 0x72, 0x61, 0x70, 0x68, 0x69, 0x63 };
        static ReadOnlySpan<byte> k_Perspective => new byte[] { 0x70, 0x65, 0x72, 0x73, 0x70, 0x65, 0x63, 0x74, 0x69, 0x76, 0x65 };

        protected override bool TryReadEnum(ReadOnlySpan<byte> utf8Value, out CameraType result)
        {
            if (utf8Value.SequenceEqual(k_Perspective)) { result = CameraType.Perspective; return true; }
            if (utf8Value.SequenceEqual(k_Orthographic)) { result = CameraType.Orthographic; return true; }

            result = default;
            return false;
        }

        protected override ReadOnlySpan<byte> GetUtf8(CameraType value)
        {
            switch (value)
            {
                case CameraType.Orthographic: return k_Orthographic;
                case CameraType.Perspective: return k_Perspective;
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value, null);
            }
        }
    }

    class ImageMimeTypeValueConverter : EnumOrRawValueConverter<ImageMimeType>
    {
        static ReadOnlySpan<byte> k_Jpeg => new byte[] { 0x69, 0x6D, 0x61, 0x67, 0x65, 0x2F, 0x6A, 0x70, 0x65, 0x67 };
        static ReadOnlySpan<byte> k_Png => new byte[] { 0x69, 0x6D, 0x61, 0x67, 0x65, 0x2F, 0x70, 0x6E, 0x67 };
        static ReadOnlySpan<byte> k_Ktx2 => new byte[] { 0x69, 0x6D, 0x61, 0x67, 0x65, 0x2F, 0x6B, 0x74, 0x78, 0x32 };
        static ReadOnlySpan<byte> k_WebP => new byte[] { 0x69, 0x6D, 0x61, 0x67, 0x65, 0x2F, 0x77, 0x65, 0x62, 0x70 };

        protected override bool TryReadEnum(ReadOnlySpan<byte> utf8Value, out ImageMimeType result)
        {
            if (utf8Value.SequenceEqual(k_Jpeg)) { result = ImageMimeType.Jpeg; return true; }
            if (utf8Value.SequenceEqual(k_Png)) { result = ImageMimeType.Png; return true; }
            if (utf8Value.SequenceEqual(k_Ktx2)) { result = ImageMimeType.Ktx2; return true; }
            if (utf8Value.SequenceEqual(k_WebP)) { result = ImageMimeType.WebP; return true; }

            result = default;
            return false;
        }

        protected override ReadOnlySpan<byte> GetUtf8(ImageMimeType value)
        {
            switch (value)
            {
                case ImageMimeType.Jpeg: return k_Jpeg;
                case ImageMimeType.Png: return k_Png;
                case ImageMimeType.Ktx2: return k_Ktx2;
                case ImageMimeType.WebP: return k_WebP;
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value, null);
            }
        }
    }

    class ExtensionValueConverter : EnumOrRawValueConverter<Extension>
    {
        static ReadOnlySpan<byte> k_DracoMeshCompression => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x64, 0x72, 0x61, 0x63, 0x6F, 0x5F, 0x6D, 0x65, 0x73, 0x68, 0x5F, 0x63, 0x6F, 0x6D, 0x70, 0x72, 0x65, 0x73, 0x73, 0x69, 0x6F, 0x6E };
        static ReadOnlySpan<byte> k_LightsPunctual => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x6C, 0x69, 0x67, 0x68, 0x74, 0x73, 0x5F, 0x70, 0x75, 0x6E, 0x63, 0x74, 0x75, 0x61, 0x6C };
        static ReadOnlySpan<byte> k_MaterialsPbrSpecularGlossiness => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x6D, 0x61, 0x74, 0x65, 0x72, 0x69, 0x61, 0x6C, 0x73, 0x5F, 0x70, 0x62, 0x72, 0x53, 0x70, 0x65, 0x63, 0x75, 0x6C, 0x61, 0x72, 0x47, 0x6C, 0x6F, 0x73, 0x73, 0x69, 0x6E, 0x65, 0x73, 0x73 };
        static ReadOnlySpan<byte> k_MaterialsTransmission => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x6D, 0x61, 0x74, 0x65, 0x72, 0x69, 0x61, 0x6C, 0x73, 0x5F, 0x74, 0x72, 0x61, 0x6E, 0x73, 0x6D, 0x69, 0x73, 0x73, 0x69, 0x6F, 0x6E };
        static ReadOnlySpan<byte> k_MaterialsUnlit => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x6D, 0x61, 0x74, 0x65, 0x72, 0x69, 0x61, 0x6C, 0x73, 0x5F, 0x75, 0x6E, 0x6C, 0x69, 0x74 };
        static ReadOnlySpan<byte> k_MeshGPUInstancing => new byte[] { 0x45, 0x58, 0x54, 0x5F, 0x6D, 0x65, 0x73, 0x68, 0x5F, 0x67, 0x70, 0x75, 0x5F, 0x69, 0x6E, 0x73, 0x74, 0x61, 0x6E, 0x63, 0x69, 0x6E, 0x67 };
        static ReadOnlySpan<byte> k_MeshQuantization => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x6D, 0x65, 0x73, 0x68, 0x5F, 0x71, 0x75, 0x61, 0x6E, 0x74, 0x69, 0x7A, 0x61, 0x74, 0x69, 0x6F, 0x6E };
        static ReadOnlySpan<byte> k_TextureBasisUniversal => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x74, 0x65, 0x78, 0x74, 0x75, 0x72, 0x65, 0x5F, 0x62, 0x61, 0x73, 0x69, 0x73, 0x75 };
        static ReadOnlySpan<byte> k_TextureTransform => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x74, 0x65, 0x78, 0x74, 0x75, 0x72, 0x65, 0x5F, 0x74, 0x72, 0x61, 0x6E, 0x73, 0x66, 0x6F, 0x72, 0x6D };
        static ReadOnlySpan<byte> k_MaterialsClearcoat => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x6D, 0x61, 0x74, 0x65, 0x72, 0x69, 0x61, 0x6C, 0x73, 0x5F, 0x63, 0x6C, 0x65, 0x61, 0x72, 0x63, 0x6F, 0x61, 0x74 };
        static ReadOnlySpan<byte> k_MaterialsVariants => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x6D, 0x61, 0x74, 0x65, 0x72, 0x69, 0x61, 0x6C, 0x73, 0x5F, 0x76, 0x61, 0x72, 0x69, 0x61, 0x6E, 0x74, 0x73 };
        static ReadOnlySpan<byte> k_MeshoptCompression => new byte[] { 0x45, 0x58, 0x54, 0x5F, 0x6D, 0x65, 0x73, 0x68, 0x6F, 0x70, 0x74, 0x5F, 0x63, 0x6F, 0x6D, 0x70, 0x72, 0x65, 0x73, 0x73, 0x69, 0x6F, 0x6E };
        static ReadOnlySpan<byte> k_MaterialsIor => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x6D, 0x61, 0x74, 0x65, 0x72, 0x69, 0x61, 0x6C, 0x73, 0x5F, 0x69, 0x6F, 0x72 };
        static ReadOnlySpan<byte> k_MaterialsSheen => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x6D, 0x61, 0x74, 0x65, 0x72, 0x69, 0x61, 0x6C, 0x73, 0x5F, 0x73, 0x68, 0x65, 0x65, 0x6E };
        static ReadOnlySpan<byte> k_MaterialsSpecular => new byte[] { 0x4B, 0x48, 0x52, 0x5F, 0x6D, 0x61, 0x74, 0x65, 0x72, 0x69, 0x61, 0x6C, 0x73, 0x5F, 0x73, 0x70, 0x65, 0x63, 0x75, 0x6C, 0x61, 0x72 };
        static ReadOnlySpan<byte> k_TextureWebP => new byte[] { 0x45, 0x58, 0x54, 0x5F, 0x74, 0x65, 0x78, 0x74, 0x75, 0x72, 0x65, 0x5F, 0x77, 0x65, 0x62, 0x70 };
        static ReadOnlySpan<byte> k_AnimationPointer => new byte[]
        {
            0x4B, 0x48, 0x52, 0x5F, 0x61, 0x6E, 0x69, 0x6D, 0x61, 0x74, 0x69, 0x6F, 0x6E, 0x5F, 0x70, 0x6F, 0x69,
            0x6E, 0x74, 0x65, 0x72
        };

        protected override bool TryReadEnum(ReadOnlySpan<byte> utf8Value, out Extension result)
        {
            if (utf8Value.SequenceEqual(k_DracoMeshCompression)) { result = Extension.DracoMeshCompression; return true; }
            if (utf8Value.SequenceEqual(k_LightsPunctual)) { result = Extension.LightsPunctual; return true; }
            if (utf8Value.SequenceEqual(k_MaterialsPbrSpecularGlossiness)) { result = Extension.MaterialsPbrSpecularGlossiness; return true; }
            if (utf8Value.SequenceEqual(k_MaterialsTransmission)) { result = Extension.MaterialsTransmission; return true; }
            if (utf8Value.SequenceEqual(k_MaterialsUnlit)) { result = Extension.MaterialsUnlit; return true; }
            if (utf8Value.SequenceEqual(k_MeshGPUInstancing)) { result = Extension.MeshGPUInstancing; return true; }
            if (utf8Value.SequenceEqual(k_MeshQuantization)) { result = Extension.MeshQuantization; return true; }
            if (utf8Value.SequenceEqual(k_TextureBasisUniversal)) { result = Extension.TextureBasisUniversal; return true; }
            if (utf8Value.SequenceEqual(k_TextureTransform)) { result = Extension.TextureTransform; return true; }
            if (utf8Value.SequenceEqual(k_MaterialsClearcoat)) { result = Extension.MaterialsClearcoat; return true; }
            if (utf8Value.SequenceEqual(k_MaterialsVariants)) { result = Extension.MaterialsVariants; return true; }
            if (utf8Value.SequenceEqual(k_MeshoptCompression)) { result = Extension.MeshoptCompression; return true; }
            if (utf8Value.SequenceEqual(k_MaterialsIor)) { result = Extension.MaterialsIor; return true; }
            if (utf8Value.SequenceEqual(k_MaterialsSheen)) { result = Extension.MaterialsSheen; return true; }
            if (utf8Value.SequenceEqual(k_MaterialsSpecular)) { result = Extension.MaterialsSpecular; return true; }
            if (utf8Value.SequenceEqual(k_TextureWebP)) { result = Extension.TextureWebP; return true; }
            if (utf8Value.SequenceEqual(k_AnimationPointer)) { result = Extension.AnimationPointer; return true; }

            result = default;
            return false;
        }

        protected override ReadOnlySpan<byte> GetUtf8(Extension value)
        {
            switch (value)
            {
                case Extension.DracoMeshCompression: return k_DracoMeshCompression;
                case Extension.LightsPunctual: return k_LightsPunctual;
                case Extension.MaterialsPbrSpecularGlossiness: return k_MaterialsPbrSpecularGlossiness;
                case Extension.MaterialsTransmission: return k_MaterialsTransmission;
                case Extension.MaterialsUnlit: return k_MaterialsUnlit;
                case Extension.MeshGPUInstancing: return k_MeshGPUInstancing;
                case Extension.MeshQuantization: return k_MeshQuantization;
                case Extension.TextureBasisUniversal: return k_TextureBasisUniversal;
                case Extension.TextureTransform: return k_TextureTransform;
                case Extension.MaterialsClearcoat: return k_MaterialsClearcoat;
                case Extension.MaterialsVariants: return k_MaterialsVariants;
                case Extension.MeshoptCompression: return k_MeshoptCompression;
                case Extension.MaterialsIor: return k_MaterialsIor;
                case Extension.MaterialsSheen: return k_MaterialsSheen;
                case Extension.MaterialsSpecular: return k_MaterialsSpecular;
                case Extension.TextureWebP: return k_TextureWebP;
                case Extension.AnimationPointer: return k_AnimationPointer;
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value, null);
            }
        }
    }

    class LightTypeValueConverter : EnumOrRawValueConverter<LightType>
    {
        static ReadOnlySpan<byte> k_Spot => new byte[] { 0x73, 0x70, 0x6F, 0x74 };
        static ReadOnlySpan<byte> k_Directional => new byte[] { 0x64, 0x69, 0x72, 0x65, 0x63, 0x74, 0x69, 0x6F, 0x6E, 0x61, 0x6C };
        static ReadOnlySpan<byte> k_Point => new byte[] { 0x70, 0x6F, 0x69, 0x6E, 0x74 };

        protected override bool TryReadEnum(ReadOnlySpan<byte> utf8Value, out LightType result)
        {
            if (utf8Value.SequenceEqual(k_Spot)) { result = LightType.Spot; return true; }
            if (utf8Value.SequenceEqual(k_Directional)) { result = LightType.Directional; return true; }
            if (utf8Value.SequenceEqual(k_Point)) { result = LightType.Point; return true; }

            result = default;
            return false;
        }

        protected override ReadOnlySpan<byte> GetUtf8(LightType value)
        {
            switch (value)
            {
                case LightType.Spot: return k_Spot;
                case LightType.Directional: return k_Directional;
                case LightType.Point: return k_Point;
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value, null);
            }
        }
    }

#if UNITY_ANIMATION || GLTFAST_ANIMATION
    class AnimationPathValueConverter : EnumOrRawValueConverter<AnimationPath>
    {
        static ReadOnlySpan<byte> k_Translation => new byte[] { 0x74, 0x72, 0x61, 0x6E, 0x73, 0x6C, 0x61, 0x74, 0x69, 0x6F, 0x6E };
        static ReadOnlySpan<byte> k_Rotation => new byte[] { 0x72, 0x6F, 0x74, 0x61, 0x74, 0x69, 0x6F, 0x6E };
        static ReadOnlySpan<byte> k_Scale => new byte[] { 0x73, 0x63, 0x61, 0x6C, 0x65 };
        static ReadOnlySpan<byte> k_Weights => new byte[] { 0x77, 0x65, 0x69, 0x67, 0x68, 0x74, 0x73 };
        static ReadOnlySpan<byte> k_Pointer => new byte[] { 0x70, 0x6F, 0x69, 0x6E, 0x74, 0x65, 0x72 };

        protected override bool TryReadEnum(ReadOnlySpan<byte> utf8Value, out AnimationPath result)
        {
            if (utf8Value.SequenceEqual(k_Translation)) { result = AnimationPath.Translation; return true; }
            if (utf8Value.SequenceEqual(k_Rotation)) { result = AnimationPath.Rotation; return true; }
            if (utf8Value.SequenceEqual(k_Scale)) { result = AnimationPath.Scale; return true; }
            if (utf8Value.SequenceEqual(k_Weights)) { result = AnimationPath.Weights; return true; }
            if (utf8Value.SequenceEqual(k_Pointer)) { result = AnimationPath.Pointer; return true; }

            result = default;
            return false;
        }

        protected override ReadOnlySpan<byte> GetUtf8(AnimationPath value)
        {
            switch (value)
            {
                case AnimationPath.Translation: return k_Translation;
                case AnimationPath.Rotation: return k_Rotation;
                case AnimationPath.Scale: return k_Scale;
                case AnimationPath.Weights: return k_Weights;
                case AnimationPath.Pointer: return k_Pointer;
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value, null);
            }
        }
    }

    class InterpolationValueConverter : EnumOrRawValueConverter<Interpolation>
    {
        static ReadOnlySpan<byte> k_Linear => new byte[] { 0x4C, 0x49, 0x4E, 0x45, 0x41, 0x52 };
        static ReadOnlySpan<byte> k_Step => new byte[] { 0x53, 0x54, 0x45, 0x50 };
        static ReadOnlySpan<byte> k_CubicSpline => new byte[] { 0x43, 0x55, 0x42, 0x49, 0x43, 0x53, 0x50, 0x4C, 0x49, 0x4E, 0x45 };

        protected override bool TryReadEnum(ReadOnlySpan<byte> utf8Value, out Interpolation result)
        {
            if (utf8Value.SequenceEqual(k_Linear)) { result = Interpolation.Linear; return true; }
            if (utf8Value.SequenceEqual(k_Step)) { result = Interpolation.Step; return true; }
            if (utf8Value.SequenceEqual(k_CubicSpline)) { result = Interpolation.CubicSpline; return true; }

            result = default;
            return false;
        }

        protected override ReadOnlySpan<byte> GetUtf8(Interpolation value)
        {
            switch (value)
            {
                case Interpolation.Linear: return k_Linear;
                case Interpolation.Step: return k_Step;
                case Interpolation.CubicSpline: return k_CubicSpline;
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value, null);
            }
        }
    }
#endif
}
