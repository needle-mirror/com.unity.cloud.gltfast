// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// A design-time import runs in the Unity Editor outside Play Mode, whether or not its result is
    /// serialized into the project, in contrast to an import running in Play Mode or in a player.
    /// </summary>
    static class DesignTimeImport
    {
        /// <summary>
        /// True while the current import is a design-time import.
        /// </summary>
#if UNITY_EDITOR
        public static bool Active => !UnityEditor.EditorApplication.isPlaying;
#else
        public static bool Active => false;
#endif
    }
}
