// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// Main-thread time glTFast may spend per frame on import, instantiation and export.
    /// </summary>
    /// <remarks>
    /// <para>
    /// All glTFast operations share one budget window per frame. Work that does not fit into the remainder of the
    /// window is deferred to a later frame, keeping the frame rate stable at the cost of longer overall durations.
    /// </para>
    /// <para>
    /// <see cref="Default"/> applies to every operation that is not given a budget of its own. It is read each time
    /// a budget is checked, so changing it takes effect immediately, including for operations already running.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Load as fast as possible while a loading screen is shown.
    /// FrameBudget.Default = FrameBudget.Unlimited;
    ///
    /// // Keep the frame rate stable during gameplay.
    /// FrameBudget.Default = FrameBudget.FromMilliseconds(4);
    ///
    /// // Opt a single import out of the budget.
    /// var gltf = new GltfImport(frameBudget: FrameBudget.Unlimited);
    /// </code>
    /// </example>
    public readonly struct FrameBudget : IEquatable<FrameBudget>
    {
        const float k_FallbackTargetFrameRate = 30;

        enum Kind : byte
        {
            FractionOfTargetFrameTime,
            Seconds,
            Unlimited,
        }

        readonly Kind m_Kind;
        readonly float m_Value;

        FrameBudget(Kind kind, float value)
        {
            m_Kind = kind;
            m_Value = value;
        }

        /// <summary>
        /// Budget used by every operation that is not given one explicitly. Defaults to half the target frame
        /// time (<see cref="FromTargetFrameTime"/> with a fraction of 0.5).
        /// </summary>
        public static FrameBudget Default { get; set; } = FromTargetFrameTime(.5f);

        /// <summary>
        /// A budget that never defers work. Operations finish as fast as possible, but may stall frames for as long as
        /// they take.
        /// </summary>
        public static FrameBudget Unlimited => new(Kind.Unlimited, 0);

        /// <summary>
        /// True for <see cref="Unlimited"/>.
        /// </summary>
        public bool IsUnlimited => m_Kind == Kind.Unlimited;

        /// <summary>
        /// A fixed budget.
        /// </summary>
        /// <param name="milliseconds">Main-thread time per frame in milliseconds. Must not be negative.</param>
        /// <returns>The budget.</returns>
        public static FrameBudget FromMilliseconds(float milliseconds)
        {
            if (!(milliseconds >= 0))
                throw new ArgumentOutOfRangeException(nameof(milliseconds), milliseconds, "Must not be negative.");
            return new FrameBudget(Kind.Seconds, milliseconds / 1000f);
        }

        /// <summary>
        /// A budget relative to the target frame time, as set by <see cref="Application.targetFrameRate"/>. A frame
        /// rate of 30 is assumed while none is set. Follows changes to the target frame rate.
        /// </summary>
        /// <param name="fraction">Fraction of the target frame time. Keep it well below 1, so there is enough time left
        /// for other game logic and rendering. Must not be negative.</param>
        /// <returns>The budget.</returns>
        public static FrameBudget FromTargetFrameTime(float fraction)
        {
            if (!(fraction >= 0))
                throw new ArgumentOutOfRangeException(nameof(fraction), fraction, "Must not be negative.");
            return new FrameBudget(Kind.FractionOfTargetFrameTime, fraction);
        }

        /// <summary>
        /// Budget in seconds. Only valid if not <see cref="IsUnlimited"/>.
        /// </summary>
        /// <param name="targetFrameRate">Current <see cref="Application.targetFrameRate"/>.</param>
        /// <returns>Budget in seconds.</returns>
        internal float GetSeconds(int targetFrameRate)
        {
            if (m_Kind != Kind.FractionOfTargetFrameTime)
                return m_Value;
            return m_Value / (targetFrameRate > 0 ? targetFrameRate : k_FallbackTargetFrameRate);
        }

        /// <inheritdoc />
        public bool Equals(FrameBudget other) =>
            m_Kind == other.m_Kind && (m_Kind == Kind.Unlimited || m_Value.Equals(other.m_Value));

        /// <inheritdoc />
        public override bool Equals(object obj) => obj is FrameBudget other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => m_Kind == Kind.Unlimited ? 0 : HashCode.Combine(m_Kind, m_Value);

        /// <summary>
        /// Compares two budgets for equality.
        /// </summary>
        /// <param name="left">First budget.</param>
        /// <param name="right">Second budget.</param>
        /// <returns>True if both describe the same budget.</returns>
        public static bool operator ==(FrameBudget left, FrameBudget right) => left.Equals(right);

        /// <summary>
        /// Compares two budgets for inequality.
        /// </summary>
        /// <param name="left">First budget.</param>
        /// <param name="right">Second budget.</param>
        /// <returns>True if the budgets differ.</returns>
        public static bool operator !=(FrameBudget left, FrameBudget right) => !left.Equals(right);

        /// <inheritdoc />
        public override string ToString() => m_Kind switch
        {
            Kind.Unlimited => "Unlimited",
            Kind.Seconds => $"{m_Value * 1000f} ms",
            _ => $"{m_Value} of target frame time",
        };
    }
}
