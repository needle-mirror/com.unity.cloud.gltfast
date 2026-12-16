// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.IO;
using System.Text;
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
    /// Application-specific data (<c>extras</c>) of a glTF JSON object.
    /// </summary>
    /// <remarks>
    /// The glTF specification allows <c>extras</c> to be any JSON value, not just an object. When it is
    /// an object, its properties are accessible through <see cref="IPropertyContainer"/>. Otherwise
    /// <see cref="Kind"/> reports the actual kind and <see cref="RawValue"/> provides the value.
    /// </remarks>
    /// <seealso href="https://registry.khronos.org/glTF/specs/2.0/glTF-2.0.html#reference-extras"/>
    public class ExtrasContainer : AdditionalPropertyContainer
    {
        /// <summary>
        /// The <c>extras</c> value, if it is not a JSON object.
        /// </summary>
        /// <remarks>
        /// <para>
        /// A default <see cref="JsonElement"/> reports <see cref="JsonValueKind.Undefined"/>, which
        /// serves as the "this is a regular JSON object" sentinel.
        /// </para>
        /// <para>
        /// Serialization writes this value verbatim and ignores everything else, so anything that
        /// populates the object form has to reset it first. <see cref="Set{T}"/> and
        /// <see cref="Clear"/> do; a derived type that declares a (de-)serialized member, like
        /// <see cref="MeshExtras.TargetNames"/>, has to do the same in its setter.
        /// </para>
        /// </remarks>
        internal JsonElement RawValueElement { get; set; }

        /// <summary>
        /// The kind of JSON value this <c>extras</c> holds.
        /// </summary>
        /// <remarks>
        /// <see cref="ValueKind.Object"/> for the common case, where the properties are accessible via
        /// <see cref="AdditionalPropertyContainer.Count"/>,
        /// <see cref="AdditionalPropertyContainer.Keys"/>, the indexer and
        /// <see cref="AdditionalPropertyContainer.TryGetValue{T}"/>. Any other kind means the glTF
        /// carried a non-object <c>extras</c> value; read it via <see cref="RawValue"/>. In that case
        /// this container has no properties, so <c>Count</c> is 0 and <c>Keys</c> is empty.
        /// </remarks>
        [JsonIgnore]
        public ValueKind Kind => RawValueElement.ValueKind == JsonValueKind.Undefined
            ? ValueKind.Object
            : (ValueKind)RawValueElement.ValueKind;

        /// <summary>
        /// The <c>extras</c> value, for when <see cref="Kind"/> is not <see cref="ValueKind.Object"/>.
        /// </summary>
        /// <value>The value. Of kind <see cref="ValueKind.Undefined"/> if <c>extras</c> is an object.</value>
        [JsonIgnore]
        public Value RawValue => new(RawValueElement);

        /// <inheritdoc/>
        /// <remarks>Setting a property turns this <c>extras</c> into a JSON object, discarding a
        /// non-object <see cref="RawValue"/>.</remarks>
        public override void Set<T>(string key, T value)
        {
            RawValueElement = default;
            base.Set(key, value);
        }

        /// <inheritdoc/>
        /// <remarks>Also discards a non-object <see cref="RawValue"/>.</remarks>
        public override void Clear()
        {
            RawValueElement = default;
            base.Clear();
        }

        /// <summary>
        /// Writes this <c>extras</c> value as JSON.
        /// </summary>
        /// <param name="writer">Writer to write to.</param>
        /// <param name="options">Serializer options to use.</param>
        /// <remarks>A derived type that declares a (de-)serialized member has to override this to route
        /// through its own converter, or that member is left out.</remarks>
        internal virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options)
            => ExtrasConverter.Shared.Write(writer, this, options);

        /// <summary>
        /// Obtains this <c>extras</c> value as UTF-8 encoded JSON.
        /// </summary>
        /// <param name="utf8Json">The UTF-8 encoded JSON, on success. <c>null</c> otherwise.</param>
        /// <returns>True if the value was encoded. False if it could not be serialized.</returns>
        /// <remarks>
        /// <para>
        /// Every value is preserved verbatim, including numbers, which keep their original formatting.
        /// The properties of an object are written in the order its backing dictionary yields them,
        /// which is not necessarily the order the glTF JSON declared them in.
        /// </para>
        /// <para>
        /// Pair with <see cref="TryParse"/> to obtain an equivalent container back.
        /// </para>
        /// </remarks>
        public bool TryGetRawUtf8(out byte[] utf8Json)
        {
            try
            {
                using var stream = new MemoryStream();
                using (var writer = new Utf8JsonWriter(stream))
                {
                    WriteTo(writer, GltfJsonContext.Default.Options);
                }
                utf8Json = stream.ToArray();
                return true;
            }
            catch (Exception exception)
                when (exception is JsonException or NotSupportedException or InvalidOperationException)
            {
                utf8Json = null;
                return false;
            }
        }

        /// <summary>
        /// Obtains this <c>extras</c> value as a JSON string.
        /// </summary>
        /// <returns>The JSON, or <c>null</c> if the value could not be serialized.</returns>
        /// <remarks>Transcodes the result of <see cref="TryGetRawUtf8"/> to UTF-16. Prefer
        /// <see cref="TryGetRawUtf8"/> when the result is stored or forwarded rather than displayed.
        /// </remarks>
        public string GetRawText() => TryGetRawUtf8(out var utf8Json)
            ? Encoding.UTF8.GetString(utf8Json)
            : null;

        /// <summary>
        /// Parses UTF-8 encoded JSON into an <c>extras</c> container.
        /// </summary>
        /// <param name="utf8Json">A single UTF-8 encoded JSON value.</param>
        /// <param name="container">The resulting container, on success. <c>null</c> otherwise.</param>
        /// <returns>True if the JSON was parsed. False if it is not exactly one well-formed JSON value.
        /// </returns>
        /// <remarks>Applies the same parsing rules as glTF import, so an object populates the property
        /// form and any other value is retained in <see cref="RawValue"/>.</remarks>
        public static bool TryParse(ReadOnlySpan<byte> utf8Json, out ExtrasContainer container)
        {
            try
            {
                var reader = new Utf8JsonReader(utf8Json);
                if (reader.Read())
                {
                    container = ExtrasConverter.Shared.Read(
                        ref reader,
                        typeof(ExtrasContainer),
                        GltfJsonContext.Default.Options
                        );

                    // Anything left over means the input was not a single JSON value.
                    if (container != null && !reader.Read())
                        return true;
                }
            }
            catch (Exception exception) when (exception is JsonException or NotSupportedException)
            {
                // Malformed input. Reported via the return value below.
            }

            container = null;
            return false;
        }
    }
}
