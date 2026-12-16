// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using UnityEngine;

namespace Unity.Cloud.Gltfast
{
    /// <summary>Extension methods for <see cref="IGltfReadable"/>.</summary>
    public static class GltfReadableExtensions
    {
        /// <summary>Gets the Unity material of every sub-mesh of a <see cref="MeshResult"/>, in sub-mesh order.</summary>
        /// <param name="gltf">The glTF asset the mesh was imported from.</param>
        /// <param name="meshResult">The converted mesh whose sub-mesh materials to resolve.</param>
        /// <returns>One material per sub-mesh, falling back to the default material where a primitive
        /// declares none.</returns>
        /// <remarks>Resolution needs a live import; after <see cref="GltfImport.Dispose"/> every
        /// sub-mesh resolves to the default material.</remarks>
        public static Material[] GetSubMeshMaterials(this IGltfReadable gltf, MeshResult meshResult)
        {
            var materials = new Material[meshResult.primitiveIndices.Length];
            for (var subMesh = 0; subMesh < materials.Length; subMesh++)
            {
                var materialIndex = gltf
                    .GetSourceMeshPrimitive(meshResult.meshIndex, meshResult.primitiveIndices[subMesh])
                    ?.Material;
                materials[subMesh] = (materialIndex.HasValue ? gltf.GetMaterial(materialIndex.Value) : null)
                    ?? gltf.GetDefaultMaterial();
            }

            return materials;
        }
    }
}
