// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// Defines when imported mesh data is uploaded to the GPU and whether its CPU copy is released.
    /// </summary>
    public enum MeshDataHandling
    {
        /// <summary>
        /// Mesh data is uploaded to the GPU on first use and stays readable.
        /// </summary>
        UploadOnFirstUse,
        /// <summary>
        /// Mesh data is uploaded to the GPU as soon as the mesh was created and stays readable.
        /// </summary>
        UploadImmediately,
        /// <summary>
        /// Mesh data is uploaded to the GPU as soon as the mesh was created and its CPU copy is released, making
        /// the mesh no longer readable.
        /// </summary>
        UploadImmediatelyAndRelease
    }
}
