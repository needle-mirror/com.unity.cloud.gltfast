// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// Pins a managed array and owns the resulting <see cref="GCHandle"/> and its optional
    /// <see cref="AtomicSafetyHandle"/>.
    /// </summary>
    struct PinnedManagedArray
    {
        GCHandle m_Handle;

#if ENABLE_UNITY_COLLECTIONS_CHECKS
        AtomicSafetyHandle m_Safety;
        bool m_HasSafety;
#endif

#if UNITY_INCLUDE_TESTS
        /// <summary>
        /// How many handles this instance freed. A freed handle cannot be queried, so this is the
        /// only way to tell that <see cref="Pin"/> released the one it replaced.
        /// </summary>
        internal int ReleaseCount { get; private set; }
#endif

        public bool IsAllocated => m_Handle.IsAllocated;

        public object Target => m_Handle.IsAllocated ? m_Handle.Target : null;

        public void Pin(object array)
        {
            // Pinning twice must not orphan the first handle.
            ReleaseSafetyHandle();
            Release();
            m_Handle = GCHandle.Alloc(array, GCHandleType.Pinned);
        }

#if ENABLE_UNITY_COLLECTIONS_CHECKS
        public AtomicSafetyHandle CreateSafetyHandle()
        {
            ReleaseSafetyHandle();

            m_Safety = AtomicSafetyHandle.Create();
            m_HasSafety = true;
            return m_Safety;
        }
#endif

        /// <summary>
        /// Releases the safety handle, which can throw and is not finalizer-thread-safe.
        /// </summary>
        public void ReleaseSafetyHandle()
        {
#if ENABLE_UNITY_COLLECTIONS_CHECKS
            if (!m_HasSafety)
                return;

            AtomicSafetyHandle.CheckDeallocateAndThrow(m_Safety);
            AtomicSafetyHandle.Release(m_Safety);
            m_HasSafety = false;
#endif
        }

        /// <summary>
        /// Unpins the managed array; safe on the finalizer path and idempotent.
        /// </summary>
        public void Release()
        {
            if (!m_Handle.IsAllocated)
                return;

            m_Handle.Free();
            m_Handle = default;

#if UNITY_INCLUDE_TESTS
            ReleaseCount++;
#endif
        }
    }
}
