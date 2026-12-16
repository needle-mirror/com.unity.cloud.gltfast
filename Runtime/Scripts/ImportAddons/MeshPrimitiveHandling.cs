// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

namespace Unity.Cloud.Gltfast.Addons
{
    /// <summary>
    /// How the import handles one mesh primitive, as an <see cref="IMeshGenerator"/> chooses it in
    /// <see cref="IMeshGenerator.GetMeshPrimitiveHandling"/>.
    /// </summary>
    public enum MeshPrimitiveHandling
    {
        /// <summary>
        /// The mesh primitive is left to the next add-on instance, and finally to the import itself.
        /// </summary>
        Default,

        /// <summary>
        /// The mesh primitive is omitted: the import builds no Unity mesh for it and instantiation
        /// adds nothing for it. The add-on represents it by its own means, if at all.
        /// </summary>
        Omit,

        /// <summary>
        /// The add-on generates the Unity mesh for the mesh primitive, in
        /// <see cref="IMeshGenerator.GenerateMeshAsync"/>.
        /// </summary>
        Generate,
    }
}
