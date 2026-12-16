// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Threading;

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// A <see cref="SynchronizationContext"/> that resumes continuations through the <see cref="FrameScheduler"/>, so
    /// they wait for the frame budget. Installing it around a call into add-on code makes every <c>await</c> in that
    /// call's tree a scheduling point that glTFast governs, so the add-on does not have to defer work itself.
    /// </summary>
    sealed class DeferringSynchronizationContext : SynchronizationContext
    {
        readonly Deferrer m_Deferrer;
        SynchronizationContext m_Outer;
        CancellationToken m_CancellationToken;

        public DeferringSynchronizationContext(Deferrer deferrer)
        {
            m_Deferrer = deferrer;
        }

        /// <summary>
        /// Makes this context current until the returned scope is disposed. Call around the synchronous invocation of
        /// the code to govern; the callee runs up to its first <c>await</c>, capturing this context, and the scope then
        /// restores the previous context.
        /// </summary>
        /// <param name="cancellationToken">Token of the operation being governed. Once cancellation is requested,
        /// queued continuations run without waiting for the budget, so they can observe it and finish.</param>
        /// <returns>A scope that restores the previously current context. Inert off the main thread, where there is
        /// no frame to budget.</returns>
        public InstallScope Install(CancellationToken cancellationToken)
        {
            var previous = Current;
            if (ReferenceEquals(previous, this) || !m_Deferrer.Scheduler.IsMainThread)
                return default;

            if (m_Outer == null && previous is not DeferringSynchronizationContext)
                m_Outer = previous;
            m_CancellationToken = cancellationToken;

            SetSynchronizationContext(this);
            return new InstallScope(previous);
        }

        public override void Post(SendOrPostCallback d, object state) =>
            m_Deferrer.Scheduler.Post(d, state, this, m_Deferrer, m_CancellationToken);

        public override void Send(SendOrPostCallback d, object state)
        {
            if (d == null)
                throw new ArgumentNullException(nameof(d));

            // Blocking the main thread on its own queue would deadlock.
            if (m_Deferrer.Scheduler.IsMainThread)
                d(state);
            else if (m_Outer != null)
                m_Outer.Send(d, state);
            else
                base.Send(d, state);
        }

        // The base implementation returns a plain context that posts to the thread pool. Copies have to share this
        // instance's deferrer and cancellation state.
        public override SynchronizationContext CreateCopy() => this;

        /// <summary>
        /// Restores the previously current <see cref="SynchronizationContext"/> when disposed.
        /// </summary>
        internal readonly struct InstallScope : IDisposable
        {
            readonly SynchronizationContext m_Previous;
            readonly bool m_Restore;

            public InstallScope(SynchronizationContext previous)
            {
                m_Previous = previous;
                m_Restore = true;
            }

            public void Dispose()
            {
                if (m_Restore)
                    SetSynchronizationContext(m_Previous);
            }
        }
    }
}
