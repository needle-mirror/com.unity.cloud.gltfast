// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using UnityEngine;

namespace Unity.Cloud.Gltfast
{
    static class PlatformCapabilities
    {
        static bool s_IsWebPlayer;

        public static bool ThreadsSupported => !s_IsWebPlayer;

        // A separate constraint that happens to share the test: Web may ship without exception support.
        public static bool FullExceptionSupport => !s_IsWebPlayer;

#if UNITY_INCLUDE_TESTS
        internal static void OverrideForTests(bool isWebPlayer)
        {
            s_IsWebPlayer = isWebPlayer;
        }
#endif

        // Application.platform is main-thread only, so it is read once here and never from a job or continuation.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void Initialize()
        {
            s_IsWebPlayer = Application.platform == RuntimePlatform.WebGLPlayer;
        }
    }
}
