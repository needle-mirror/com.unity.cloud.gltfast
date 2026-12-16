// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

#if UNITY_ENTITIES_GRAPHICS

using System;
using UnityEngine;

namespace Unity.Cloud.Gltfast
{
    readonly struct RenderMeshArrayKey : IEquatable<RenderMeshArrayKey>
    {
        readonly Mesh m_Mesh;
        readonly Material[] m_Materials;

        public RenderMeshArrayKey(Mesh mesh, Material[] materials)
        {
            m_Mesh = mesh;
            m_Materials = materials;
        }

        public bool Equals(RenderMeshArrayKey other)
        {
            if (m_Mesh != other.m_Mesh || m_Materials.Length != other.m_Materials.Length)
                return false;
            for (var i = 0; i < m_Materials.Length; i++)
            {
                if (m_Materials[i] != other.m_Materials[i])
                    return false;
            }
            return true;
        }

        public override bool Equals(object obj) => obj is RenderMeshArrayKey other && Equals(other);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(m_Mesh);
            foreach (var material in m_Materials)
                hash.Add(material);
            return hash.ToHashCode();
        }
    }
}

#endif // UNITY_ENTITIES_GRAPHICS
