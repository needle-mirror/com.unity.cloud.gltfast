// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

namespace Unity.Cloud.Gltfast.Addons
{
    /// <summary>
    /// A Unity mesh an <see cref="IMeshGenerator"/> generated, as
    /// <see cref="IMeshGenerator.GenerateMeshAsync"/> returns it.
    /// </summary>
    public readonly struct GeneratedMesh
    {
        /// <summary>
        /// The generated Unity mesh, or <see langword="null"/> if it could not be created.
        /// </summary>
        public UnityEngine.Mesh Mesh { get; }

        /// <summary>
        /// Whether the mesh has the mesh primitives' vertices in accessor order, one mesh primitive after the
        /// other, so the import applies their morph targets to it.
        /// </summary>
        public bool AcceptsMorphTargets { get; }

        /// <summary>
        /// Creates a generated mesh.
        /// </summary>
        /// <param name="mesh">The generated Unity mesh, or <see langword="null"/> if it could not be
        /// created.</param>
        /// <param name="acceptsMorphTargets">Whether the mesh has the mesh primitives' vertices in accessor
        /// order, so the import applies their morph targets to it.</param>
        public GeneratedMesh(UnityEngine.Mesh mesh, bool acceptsMorphTargets)
        {
            Mesh = mesh;
            AcceptsMorphTargets = acceptsMorphTargets;
        }
    }
}
