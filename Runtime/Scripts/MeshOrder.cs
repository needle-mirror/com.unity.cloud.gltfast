// SPDX-FileCopyrightText: 2024 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Unity.Cloud.Gltfast.Addons;

namespace Unity.Cloud.Gltfast
{
    readonly struct MeshOrder : IDisposable
    {
        public readonly MeshGeneratorBase generator;
        public readonly Task<GeneratedMesh> addonMeshTask;

        readonly List<MeshSubset> m_Recipients;

        public MeshOrder(MeshGeneratorBase generator)
        {
            this.generator = generator;
            addonMeshTask = null;
            m_Recipients = new List<MeshSubset>();
        }

        public MeshOrder(Task<GeneratedMesh> addonMeshTask)
        {
            generator = null;
            this.addonMeshTask = addonMeshTask;
            m_Recipients = new List<MeshSubset>();
        }

        public void AddRecipient(MeshSubset subset) => m_Recipients.Add(subset);

        public IReadOnlyList<MeshSubset> Recipients => m_Recipients;

        public Task<UnityEngine.Mesh> CreateMeshAsync(CancellationToken cancellationToken) =>
            generator != null ? generator.CreateMeshAsync(cancellationToken) : GetAddonMeshAsync(addonMeshTask);

        static async Task<UnityEngine.Mesh> GetAddonMeshAsync(Task<GeneratedMesh> task) => (await task).Mesh;

        public void Dispose()
        {
            generator?.Dispose();
        }
    }
}
