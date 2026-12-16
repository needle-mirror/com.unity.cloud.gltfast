// SPDX-FileCopyrightText: 2025 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// Wraps a managed array and provides a <see cref="ReadOnlyNativeArray{T}"/> for accessing it.
    /// </summary>
    sealed class ReadOnlyNativeArrayFromManagedArray<T> : IDisposable
        where T : unmanaged
    {
        public ReadOnlyNativeArray<T> Array { get; }

        PinnedManagedArray m_Pin;

        public unsafe ReadOnlyNativeArrayFromManagedArray(T[] original)
        {
            if (original == null)
                throw new ArgumentNullException(nameof(original));

            m_Pin.Pin(original);
            fixed (void* bufferAddress = &original[0])
            {
#if ENABLE_UNITY_COLLECTIONS_CHECKS
                var safety = m_Pin.CreateSafetyHandle();
                Array = new ReadOnlyNativeArray<T>(bufferAddress, original.Length, ref safety);
#else
                Array = new ReadOnlyNativeArray<T>(bufferAddress, original.Length);
#endif
            }
        }

        internal bool IsBufferHandleAllocated => m_Pin.IsAllocated;

        /// <summary>
        /// Releases the pin on the managed array and invalidates every
        /// <see cref="ReadOnlyNativeArray{T}" /> derived from it. Repeated calls are a no-op.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~ReadOnlyNativeArrayFromManagedArray() => Dispose(false);

        void Dispose(bool disposing)
        {
            if (disposing)
                m_Pin.ReleaseSafetyHandle();

            m_Pin.Release();
        }
    }
}
