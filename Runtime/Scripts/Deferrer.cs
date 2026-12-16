// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System.Threading;
using Unity.Jobs;

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// Defers one operation's main-thread work to later frames through the shared <see cref="FrameScheduler"/>.
    /// </summary>
    sealed class Deferrer
    {
        readonly FrameBudget? m_Budget;

        /// <summary>
        /// Creates a deferrer.
        /// </summary>
        /// <param name="budget">The operation's own budget, or null to follow <see cref="FrameBudget.Default"/>.</param>
        /// <param name="scheduler">Scheduler to use. Null for <see cref="FrameScheduler.Instance"/>.</param>
        public Deferrer(FrameBudget? budget, FrameScheduler scheduler = null)
        {
            m_Budget = budget;
            Scheduler = scheduler ?? FrameScheduler.Instance;
        }

        public FrameScheduler Scheduler { get; }

        public FrameBudget Budget => m_Budget ?? FrameBudget.Default;

        /// <summary>
        /// True if work of the predicted duration does not fit into the current frame's remaining budget.
        /// </summary>
        /// <param name="predictedDurationSeconds">Predicted duration of the upcoming work in seconds.</param>
        /// <returns>True if the work should be deferred or moved off the main thread.</returns>
        public bool ShouldDefer(float predictedDurationSeconds = 0f) =>
            Scheduler.ShouldDefer(Budget, predictedDurationSeconds);

        /// <summary>
        /// Continues right away if work of the predicted duration fits into the current frame, otherwise in a later
        /// frame.
        /// </summary>
        /// <param name="predictedDurationSeconds">Predicted duration of the upcoming work in seconds.</param>
        /// <param name="cancellationToken">Token of the operation. Once cancellation is requested, a deferred
        /// continuation runs at the next pump without waiting for the budget, so it can observe the cancellation.</param>
        /// <returns>The awaitable.</returns>
        public FrameScheduler.YieldAwaitable YieldAsync(
            float predictedDurationSeconds = 0f,
            CancellationToken cancellationToken = default
            ) =>
            new(this, predictedDurationSeconds, cancellationToken);

        /// <inheritdoc cref="YieldAsync(float,CancellationToken)"/>
        public FrameScheduler.YieldAwaitable YieldAsync(CancellationToken cancellationToken) =>
            YieldAsync(0f, cancellationToken);

        /// <summary>
        /// Continues once the job completed, and completes it.
        /// </summary>
        /// <param name="handle">The job to wait for.</param>
        /// <returns>The awaitable.</returns>
        public FrameScheduler.JobAwaitable WaitAsync(JobHandle handle) => new(this, handle);
    }
}
