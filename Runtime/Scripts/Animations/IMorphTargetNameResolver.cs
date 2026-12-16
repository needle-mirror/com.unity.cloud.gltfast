// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

namespace Unity.Cloud.Gltfast.Animations
{
    /// <summary>
    /// Resolves a glTF morph target to the name of the blend shape glTFast created for it on the Unity mesh.
    /// </summary>
    /// <remarks>
    /// The blend shape index on the Unity mesh equals the glTF morph target index. Backends that address blend
    /// shapes by index (e.g. <see cref="UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight"/>) don't need the
    /// name; backends that bind by name (e.g. an <see cref="UnityEngine.AnimationClip"/> curve on
    /// <c>blendShape.&lt;name&gt;</c>) do.
    /// </remarks>
    /// <seealso cref="IAnimationProcessor.AddMorphTargetWeightCurves"/>
    public interface IMorphTargetNameResolver
    {
        /// <summary>
        /// Gets the name of the blend shape created for a morph target.
        /// </summary>
        /// <param name="targetIndex">glTF morph target index, which equals the Unity blend shape index.</param>
        /// <returns>The blend shape's name, as it is on the Unity mesh. All Unity meshes created from one glTF
        /// mesh use the same names.</returns>
        string GetBlendShapeName(int targetIndex);
    }
}
