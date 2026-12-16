// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

namespace Unity.Cloud.Gltfast.Objects
{
    /// <summary>
    /// Pointer template of the
    /// <a href="https://github.com/KhronosGroup/glTF/blob/main/specification/2.0/ObjectModel.adoc">glTF asset object model</a>
    /// an <see cref="ObjectModelPointer"/> matches.
    /// </summary>
    /// <remarks>
    /// Each <c>{}</c> or <c>[]</c> placeholder stands for an index: the first is
    /// <see cref="ObjectModelPointer.Index"/>, the second <see cref="ObjectModelPointer.ElementIndex"/>.
    /// </remarks>
    enum ObjectModelPointerTemplate
    {
        /// <summary>
        /// The pointer matches no template glTFast knows.
        /// </summary>
        Unknown,
        /// <summary><c>/cameras/{}/orthographic/xmag</c></summary>
        CameraOrthographicXmag,
        /// <summary><c>/cameras/{}/orthographic/ymag</c></summary>
        CameraOrthographicYmag,
        /// <summary><c>/cameras/{}/orthographic/zfar</c></summary>
        CameraOrthographicZfar,
        /// <summary><c>/cameras/{}/orthographic/znear</c></summary>
        CameraOrthographicZnear,
        /// <summary><c>/cameras/{}/perspective/aspectRatio</c></summary>
        CameraPerspectiveAspectRatio,
        /// <summary><c>/cameras/{}/perspective/yfov</c></summary>
        CameraPerspectiveYfov,
        /// <summary><c>/cameras/{}/perspective/zfar</c></summary>
        CameraPerspectiveZfar,
        /// <summary><c>/cameras/{}/perspective/znear</c></summary>
        CameraPerspectiveZnear,
        /// <summary><c>/materials/{}/alphaCutoff</c></summary>
        MaterialAlphaCutoff,
        /// <summary><c>/materials/{}/emissiveFactor</c></summary>
        MaterialEmissiveFactor,
        /// <summary><c>/materials/{}/emissiveStrength</c> (glTF 2.1)</summary>
        MaterialEmissiveStrength,
        /// <summary><c>/materials/{}/normalTexture/scale</c></summary>
        MaterialNormalTextureScale,
        /// <summary><c>/materials/{}/occlusionTexture/strength</c></summary>
        MaterialOcclusionTextureStrength,
        /// <summary><c>/materials/{}/pbrMetallicRoughness/baseColorFactor</c></summary>
        MaterialBaseColorFactor,
        /// <summary><c>/materials/{}/pbrMetallicRoughness/metallicFactor</c></summary>
        MaterialMetallicFactor,
        /// <summary><c>/materials/{}/pbrMetallicRoughness/roughnessFactor</c></summary>
        MaterialRoughnessFactor,
        /// <summary><c>/materials/{}/emissiveTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialEmissiveTextureTransformOffset,
        /// <summary><c>/materials/{}/emissiveTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialEmissiveTextureTransformRotation,
        /// <summary><c>/materials/{}/emissiveTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialEmissiveTextureTransformScale,
        /// <summary><c>/materials/{}/normalTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialNormalTextureTransformOffset,
        /// <summary><c>/materials/{}/normalTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialNormalTextureTransformRotation,
        /// <summary><c>/materials/{}/normalTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialNormalTextureTransformScale,
        /// <summary><c>/materials/{}/occlusionTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialOcclusionTextureTransformOffset,
        /// <summary><c>/materials/{}/occlusionTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialOcclusionTextureTransformRotation,
        /// <summary><c>/materials/{}/occlusionTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialOcclusionTextureTransformScale,
        /// <summary><c>/materials/{}/pbrMetallicRoughness/baseColorTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialBaseColorTextureTransformOffset,
        /// <summary><c>/materials/{}/pbrMetallicRoughness/baseColorTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialBaseColorTextureTransformRotation,
        /// <summary><c>/materials/{}/pbrMetallicRoughness/baseColorTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialBaseColorTextureTransformScale,
        /// <summary><c>/materials/{}/pbrMetallicRoughness/metallicRoughnessTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialMetallicRoughnessTextureTransformOffset,
        /// <summary><c>/materials/{}/pbrMetallicRoughness/metallicRoughnessTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialMetallicRoughnessTextureTransformRotation,
        /// <summary><c>/materials/{}/pbrMetallicRoughness/metallicRoughnessTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialMetallicRoughnessTextureTransformScale,
        /// <summary><c>/materials/{}/extensions/KHR_materials_clearcoat/clearcoatFactor</c></summary>
        MaterialClearcoatFactor,
        /// <summary><c>/materials/{}/extensions/KHR_materials_clearcoat/clearcoatNormalTexture/scale</c></summary>
        MaterialClearcoatNormalTextureScale,
        /// <summary><c>/materials/{}/extensions/KHR_materials_clearcoat/clearcoatRoughnessFactor</c></summary>
        MaterialClearcoatRoughnessFactor,
        /// <summary><c>/materials/{}/extensions/KHR_materials_clearcoat/clearcoatNormalTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialClearcoatNormalTextureTransformOffset,
        /// <summary><c>/materials/{}/extensions/KHR_materials_clearcoat/clearcoatNormalTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialClearcoatNormalTextureTransformRotation,
        /// <summary><c>/materials/{}/extensions/KHR_materials_clearcoat/clearcoatNormalTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialClearcoatNormalTextureTransformScale,
        /// <summary><c>/materials/{}/extensions/KHR_materials_clearcoat/clearcoatRoughnessTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialClearcoatRoughnessTextureTransformOffset,
        /// <summary><c>/materials/{}/extensions/KHR_materials_clearcoat/clearcoatRoughnessTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialClearcoatRoughnessTextureTransformRotation,
        /// <summary><c>/materials/{}/extensions/KHR_materials_clearcoat/clearcoatRoughnessTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialClearcoatRoughnessTextureTransformScale,
        /// <summary><c>/materials/{}/extensions/KHR_materials_clearcoat/clearcoatTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialClearcoatTextureTransformOffset,
        /// <summary><c>/materials/{}/extensions/KHR_materials_clearcoat/clearcoatTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialClearcoatTextureTransformRotation,
        /// <summary><c>/materials/{}/extensions/KHR_materials_clearcoat/clearcoatTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialClearcoatTextureTransformScale,
        /// <summary><c>/materials/{}/extensions/KHR_materials_ior/ior</c></summary>
        MaterialIor,
        /// <summary><c>/materials/{}/extensions/KHR_materials_sheen/sheenColorFactor</c></summary>
        MaterialSheenColorFactor,
        /// <summary><c>/materials/{}/extensions/KHR_materials_sheen/sheenRoughnessFactor</c></summary>
        MaterialSheenRoughnessFactor,
        /// <summary><c>/materials/{}/extensions/KHR_materials_sheen/sheenColorTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialSheenColorTextureTransformOffset,
        /// <summary><c>/materials/{}/extensions/KHR_materials_sheen/sheenColorTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialSheenColorTextureTransformRotation,
        /// <summary><c>/materials/{}/extensions/KHR_materials_sheen/sheenColorTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialSheenColorTextureTransformScale,
        /// <summary><c>/materials/{}/extensions/KHR_materials_sheen/sheenRoughnessTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialSheenRoughnessTextureTransformOffset,
        /// <summary><c>/materials/{}/extensions/KHR_materials_sheen/sheenRoughnessTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialSheenRoughnessTextureTransformRotation,
        /// <summary><c>/materials/{}/extensions/KHR_materials_sheen/sheenRoughnessTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialSheenRoughnessTextureTransformScale,
        /// <summary><c>/materials/{}/extensions/KHR_materials_specular/specularColorFactor</c></summary>
        MaterialSpecularColorFactor,
        /// <summary><c>/materials/{}/extensions/KHR_materials_specular/specularFactor</c></summary>
        MaterialSpecularFactor,
        /// <summary><c>/materials/{}/extensions/KHR_materials_specular/specularColorTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialSpecularColorTextureTransformOffset,
        /// <summary><c>/materials/{}/extensions/KHR_materials_specular/specularColorTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialSpecularColorTextureTransformRotation,
        /// <summary><c>/materials/{}/extensions/KHR_materials_specular/specularColorTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialSpecularColorTextureTransformScale,
        /// <summary><c>/materials/{}/extensions/KHR_materials_specular/specularTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialSpecularTextureTransformOffset,
        /// <summary><c>/materials/{}/extensions/KHR_materials_specular/specularTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialSpecularTextureTransformRotation,
        /// <summary><c>/materials/{}/extensions/KHR_materials_specular/specularTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialSpecularTextureTransformScale,
        /// <summary><c>/materials/{}/extensions/KHR_materials_transmission/transmissionFactor</c></summary>
        MaterialTransmissionFactor,
        /// <summary><c>/materials/{}/extensions/KHR_materials_transmission/transmissionTexture/extensions/KHR_texture_transform/offset</c></summary>
        MaterialTransmissionTextureTransformOffset,
        /// <summary><c>/materials/{}/extensions/KHR_materials_transmission/transmissionTexture/extensions/KHR_texture_transform/rotation</c></summary>
        MaterialTransmissionTextureTransformRotation,
        /// <summary><c>/materials/{}/extensions/KHR_materials_transmission/transmissionTexture/extensions/KHR_texture_transform/scale</c></summary>
        MaterialTransmissionTextureTransformScale,
        /// <summary><c>/nodes/{}/boundingVolume/rotation</c></summary>
        NodeBoundingVolumeRotation,
        /// <summary><c>/nodes/{}/boundingVolume/scale</c></summary>
        NodeBoundingVolumeScale,
        /// <summary><c>/nodes/{}/boundingVolume/translation</c></summary>
        NodeBoundingVolumeTranslation,
        /// <summary><c>/nodes/{}/rotation</c></summary>
        NodeRotation,
        /// <summary><c>/nodes/{}/scale</c></summary>
        NodeScale,
        /// <summary><c>/nodes/{}/translation</c></summary>
        NodeTranslation,
        /// <summary><c>/nodes/{}/visible</c> (glTF 2.1)</summary>
        NodeVisible,
        /// <summary><c>/nodes/{}/weights</c></summary>
        NodeWeights,
        /// <summary><c>/nodes/{}/weights/[]</c></summary>
        NodeWeightsElement,
        /// <summary><c>/shapes/{}/box/size</c></summary>
        ShapeBoxSize,
        /// <summary><c>/shapes/{}/capsule/height</c></summary>
        ShapeCapsuleHeight,
        /// <summary><c>/shapes/{}/capsule/radiusBottom</c></summary>
        ShapeCapsuleRadiusBottom,
        /// <summary><c>/shapes/{}/capsule/radiusTop</c></summary>
        ShapeCapsuleRadiusTop,
        /// <summary><c>/shapes/{}/cylinder/height</c></summary>
        ShapeCylinderHeight,
        /// <summary><c>/shapes/{}/cylinder/radiusBottom</c></summary>
        ShapeCylinderRadiusBottom,
        /// <summary><c>/shapes/{}/cylinder/radiusTop</c></summary>
        ShapeCylinderRadiusTop,
        /// <summary><c>/shapes/{}/plane/sizeX</c></summary>
        ShapePlaneSizeX,
        /// <summary><c>/shapes/{}/plane/sizeZ</c></summary>
        ShapePlaneSizeZ,
        /// <summary><c>/shapes/{}/sphere/radius</c></summary>
        ShapeSphereRadius,
        /// <summary><c>/extensions/KHR_lights_punctual/lights/{}/color</c></summary>
        LightColor,
        /// <summary><c>/extensions/KHR_lights_punctual/lights/{}/intensity</c></summary>
        LightIntensity,
        /// <summary><c>/extensions/KHR_lights_punctual/lights/{}/range</c></summary>
        LightRange,
        /// <summary><c>/extensions/KHR_lights_punctual/lights/{}/spot/innerConeAngle</c></summary>
        LightSpotInnerConeAngle,
        /// <summary><c>/extensions/KHR_lights_punctual/lights/{}/spot/outerConeAngle</c></summary>
        LightSpotOuterConeAngle,
    }
}
