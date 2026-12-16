// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

#if DRACO_IS_RECENT

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Unity.Cloud.Gltfast.Objects;

namespace Unity.Cloud.Gltfast.Addons
{
    sealed class DracoAddon : ImportAddon<DracoAddonInstance> { }

    sealed class DracoAddonInstance : ImportAddonInstance, IMeshGenerator
    {
        readonly Dictionary<IReadOnlyList<MeshPrimitive>, Task<GeneratedMesh>> m_Tasks = new(new DecodedDataComparer());

        GltfImport m_GltfImport;

        public MeshPrimitiveHandling GetMeshPrimitiveHandling(int meshIndex, int primitiveIndex)
        {
            return m_GltfImport.GetSourceMeshPrimitive(meshIndex, primitiveIndex) is { IsDracoCompressed: true }
                ? MeshPrimitiveHandling.Generate
                : MeshPrimitiveHandling.Default;
        }

        public Task<GeneratedMesh> GenerateMeshAsync(
            int meshIndex,
            IReadOnlyList<int> primitiveIndices,
            CancellationToken cancellationToken
            )
        {
            var mesh = m_GltfImport.GetSourceMesh(meshIndex);
            var primitives = new MeshPrimitive[primitiveIndices.Count];
            for (var index = 0; index < primitives.Length; index++)
            {
                primitives[index] = mesh.Primitives[primitiveIndices[index]];
            }

            if (!m_Tasks.TryGetValue(primitives, out var task))
            {
                task = DracoMeshGenerator.GenerateMeshAsync(primitives, mesh.Name, m_GltfImport);
                m_Tasks[primitives] = task;
            }

            return task;
        }

        public override bool SupportsGltfExtension(string extensionName) =>
            extensionName == ExtensionName.DracoMeshCompression;

        public override void Inject(GltfImport gltfImport)
        {
            m_GltfImport = gltfImport;
            gltfImport.AddImportAddonInstance(this);
        }

        public override void Inject(IInstantiator instantiator) { }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                m_Tasks.Clear();
            }
        }

        sealed class DecodedDataComparer : IEqualityComparer<IReadOnlyList<MeshPrimitive>>
        {
            public bool Equals(IReadOnlyList<MeshPrimitive> x, IReadOnlyList<MeshPrimitive> y) =>
                ListEquals(x, y, (a, b) => Equals(a, b));

            public int GetHashCode(IReadOnlyList<MeshPrimitive> primitives)
            {
                var hash = new HashCode();
                foreach (var primitive in primitives)
                {
                    hash.Add(primitive.Extensions.DracoMeshCompression.BufferView);
                }
                return hash.ToHashCode();
            }

            static bool Equals(MeshPrimitive x, MeshPrimitive y)
            {
                var xDraco = x.Extensions.DracoMeshCompression;
                var yDraco = y.Extensions.DracoMeshCompression;
                return xDraco.BufferView == yDraco.BufferView
                    && Equals(xDraco.Attributes, yDraco.Attributes)
                    && x.Indices == y.Indices
                    && x.Mode == y.Mode
                    && Equals(x.Attributes, y.Attributes)
                    && ListEquals(x.Targets, y.Targets, (a, b) => Equals(a, b));
            }

            static bool Equals(Attributes x, Attributes y) =>
                ReferenceEquals(x, y)
                || (x is not null && y is not null
                    && x.Position == y.Position
                    && x.Normal == y.Normal
                    && x.Tangent == y.Tangent
                    && ListEquals(x.TexCoords, y.TexCoords, (a, b) => a == b)
                    && ListEquals(x.Colors, y.Colors, (a, b) => a == b)
                    && ListEquals(x.Joints, y.Joints, (a, b) => a == b)
                    && ListEquals(x.Weights, y.Weights, (a, b) => a == b));

            static bool Equals(MorphTarget x, MorphTarget y) =>
                ReferenceEquals(x, y)
                || (x is not null && y is not null
                    && x.Position == y.Position
                    && x.Normal == y.Normal
                    && x.Tangent == y.Tangent);

            static bool ListEquals<T>(IReadOnlyList<T> x, IReadOnlyList<T> y, Func<T, T, bool> equals)
            {
                var count = x?.Count ?? 0;
                if (count != (y?.Count ?? 0)) return false;
                for (var index = 0; index < count; index++)
                {
                    if (!equals(x[index], y[index])) return false;
                }
                return true;
            }
        }
    }
}
#endif // DRACO_IS_RECENT
