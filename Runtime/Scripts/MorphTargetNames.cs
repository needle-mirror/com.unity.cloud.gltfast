// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using Unity.Cloud.Gltfast.Animations;

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// The single source of the blend shape names of a glTF mesh's morph targets, used both when creating the
    /// blend shapes and when binding animation to them.
    /// </summary>
    sealed class MorphTargetNames : IMorphTargetNameResolver
    {
        readonly IReadOnlyList<string> m_TargetNames;

        /// <param name="targetNames">The glTF mesh's <c>extras.targetNames</c>, if any.</param>
        internal MorphTargetNames(IReadOnlyList<string> targetNames)
        {
            m_TargetNames = targetNames;
        }

        public string GetBlendShapeName(int targetIndex)
        {
            return m_TargetNames != null && targetIndex < m_TargetNames.Count && m_TargetNames[targetIndex] != null
                ? m_TargetNames[targetIndex]
                : targetIndex.ToString();
        }
    }
}
