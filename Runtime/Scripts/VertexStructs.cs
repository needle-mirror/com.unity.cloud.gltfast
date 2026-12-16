// SPDX-FileCopyrightText: 2023 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace Unity.Cloud.Gltfast.Vertex
{

    // Most struct members are never accessed, but keeping them public makes still sense for future use.
    // ReSharper disable MemberCanBePrivate.Global

    [StructLayout(LayoutKind.Sequential)]
    struct VPosNormTan
    {
        public float3 position;
        public float3 normal;
        public float4 tangent;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct VPosNorm
    {
        public float3 position;
        public float3 normal;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct VPos
    {
        public float3 position;
    }

    [StructLayout(LayoutKind.Sequential)]
    unsafe struct VBones
    {
        const float k_SumTolerance = 2e-7f;

        public fixed float weights[4];
        public fixed uint joints[4];

        /// <summary>Scales the first <paramref name="weightCount"/> weights to sum up to one.</summary>
        /// <returns>True if the weights were scaled, false if they already sum to one or the sum is not finite and positive.</returns>
        public bool TryNormalize(int weightCount)
        {
            var weightSum = 0f;
            for (var i = 0; i < weightCount; i++)
            {
                weightSum += weights[i];
            }

            if (!math.isfinite(weightSum) || weightSum <= 0 || math.abs(weightSum - 1.0f) <= k_SumTolerance)
                return false;

            for (var i = 0; i < weightCount; i++)
            {
                weights[i] /= weightSum;
            }
            return true;
        }

#if DEBUG
        public override string ToString()
        {
            return $"{joints[0]}/{weights[0]}, {joints[1]}/{weights[1]}, {joints[2]}/{weights[2]}, {joints[3]}/{weights[3]}";
        }
#endif
    }

    // ReSharper restore MemberCanBePrivate.Global
}
