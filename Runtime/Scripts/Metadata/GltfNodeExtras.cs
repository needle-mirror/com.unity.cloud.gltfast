// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using Unity.Cloud.Gltfast.Objects;
using UnityEngine;

namespace Unity.Cloud.Gltfast.Metadata
{
    /// <summary>
    /// The <c>extras</c> of the glTF node a <see cref="GameObject"/> was instantiated from.
    /// </summary>
    /// <remarks>
    /// Added during instantiation by <see cref="NodeExtrasAddonInstance"/>, which has to be enabled
    /// explicitly. The payload is stored as UTF-8 encoded JSON, so it survives serialization (and thus
    /// <see cref="UnityEngine.Object.Instantiate(UnityEngine.Object)"/>) without depending on the
    /// originating <see cref="GltfImport"/>.
    /// </remarks>
    [DisallowMultipleComponent]
    public class GltfNodeExtras : MonoBehaviour
    {
        [SerializeField]
        byte[] m_Utf8Json;

        [NonSerialized]
        ExtrasContainer m_Extras;

        [NonSerialized]
        bool m_Parsed;

        /// <summary>
        /// The <c>extras</c>, parsed on first access.
        /// </summary>
        /// <value>The same container type as <see cref="Schema.Node.Extras"/>, so the traversal API is
        /// identical. <c>null</c> if there is no payload, or if it could not be parsed.</value>
        public ExtrasContainer Extras
        {
            get
            {
                if (!m_Parsed)
                {
                    m_Parsed = true;
                    if (m_Utf8Json is { Length: > 0 }
                        && !ExtrasContainer.TryParse(m_Utf8Json, out m_Extras))
                    {
                        // The payload comes from ExtrasContainer.TryGetRawUtf8, so it always parses
                        // unless it got corrupted after the fact.
                        Debug.LogError($"Could not parse the extras JSON of \"{name}\".", this);
                    }
                }
                return m_Extras;
            }
        }

        /// <summary>
        /// The <c>extras</c> as UTF-8 encoded JSON, verbatim.
        /// </summary>
        /// <value>The JSON. Empty if there is no payload.</value>
        /// <remarks>Use this to forward, hash or store the value without paying for a parse. Note that
        /// the properties of an object are not necessarily in the order the glTF JSON declared them in.
        /// </remarks>
        public ReadOnlySpan<byte> RawUtf8 => m_Utf8Json;

        internal void SetRawUtf8(byte[] utf8Json)
        {
            m_Utf8Json = utf8Json;
            m_Extras = null;
            m_Parsed = false;
        }
    }
}
