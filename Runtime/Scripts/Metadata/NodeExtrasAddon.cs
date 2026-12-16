// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using Unity.Cloud.Gltfast.Addons;
using UnityEngine;

namespace Unity.Cloud.Gltfast.Metadata
{
    /// <summary>
    /// Import add-on that adds a <see cref="GltfNodeExtras"/> component to every instantiated <c>GameObject</c> whose
    /// glTF node carries <c>extras</c>.
    /// </summary>
    public class NodeExtrasAddon : ImportAddon<NodeExtrasAddonInstance> { }
}
