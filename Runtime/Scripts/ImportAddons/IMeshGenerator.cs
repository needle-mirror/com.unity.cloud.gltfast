// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Unity.Cloud.Gltfast.Addons
{
    /// <summary>
    /// Lets an import add-on omit mesh primitives or generate their Unity meshes, as the manual's
    /// <i>Runtime Loading</i> page describes under <i>Omitting or Generating Meshes</i>.
    /// </summary>
    public interface IMeshGenerator
    {
        /// <summary>
        /// Chooses how the import handles a mesh primitive.
        /// </summary>
        /// <param name="meshIndex">Index of the mesh.</param>
        /// <param name="primitiveIndex">Index of the mesh primitive within its mesh.</param>
        /// <returns>The handling of the mesh primitive.</returns>
        MeshPrimitiveHandling GetMeshPrimitiveHandling(int meshIndex, int primitiveIndex);

        /// <summary>
        /// Generates the Unity mesh of a set of mesh primitives this instance chose to generate.
        /// </summary>
        /// <remarks>
        /// The default implementation returns <see langword="null"/> instead of a task, so only an add-on
        /// instance that answers <see cref="MeshPrimitiveHandling.Generate"/> needs to implement it.
        /// </remarks>
        /// <param name="meshIndex">Index of the mesh.</param>
        /// <param name="primitiveIndices">Indices of the set's mesh primitives within their mesh, one per
        /// sub-mesh of the Unity mesh.</param>
        /// <param name="cancellationToken">Can be used to abort the import.</param>
        /// <returns>The generated mesh, whose <see cref="GeneratedMesh.Mesh"/> is <see langword="null"/> if it
        /// could not be created.</returns>
        Task<GeneratedMesh> GenerateMeshAsync(
            int meshIndex,
            IReadOnlyList<int> primitiveIndices,
            CancellationToken cancellationToken
            ) => null;
    }
}
