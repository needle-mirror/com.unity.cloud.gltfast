// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using Debug = UnityEngine.Debug;

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// Runs glTFast's deferred main-thread work, once per frame, within one budget window shared by all operations.
    /// </summary>
    /// <remarks>
    /// In Play Mode and in players, the budget window opens at the start of the PlayerLoop's Update phase, like a
    /// defer agent's <c>Update</c> used to reset it, and the pump runs at the end of it. In Edit Mode,
    /// <c>EditorApplication.update</c> does both.
    /// </remarks>
    sealed class FrameScheduler
    {
        static readonly SendOrPostCallback k_InvokeAction = state => ((Action)state)();

        static FrameScheduler s_Instance;
        static int s_MainThreadId;

        readonly object m_Lock = new();
        readonly List<JobWait> m_JobWaits = new();
        readonly Stack<Queue<WorkItem>> m_QueuePool = new();
        readonly int m_MainThreadId;

        Queue<WorkItem> m_Queue = new();
        long m_WindowStart;
        int m_TargetFrameRate;

        /// <summary>
        /// Creates a scheduler that nothing pumps. Use <see cref="Instance"/> outside of tests.
        /// </summary>
        internal FrameScheduler()
        {
            m_MainThreadId = s_MainThreadId != 0 ? s_MainThreadId : Thread.CurrentThread.ManagedThreadId;
            m_WindowStart = Stopwatch.GetTimestamp();
            m_TargetFrameRate = -1;
        }

        /// <summary>
        /// The scheduler all glTFast operations share.
        /// </summary>
        internal static FrameScheduler Instance => s_Instance ??= new FrameScheduler();

        internal bool IsMainThread => Thread.CurrentThread.ManagedThreadId == m_MainThreadId;

        /// <summary>
        /// Number of continuations and job waits not yet resumed.
        /// </summary>
        internal int PendingCount
        {
            get
            {
                lock (m_Lock)
                    return m_Queue.Count + m_JobWaits.Count;
            }
        }

        internal bool ShouldDefer(FrameBudget budget, float predictedDurationSeconds)
        {
            if (budget.IsUnlimited)
                return false;
            var elapsed = (Stopwatch.GetTimestamp() - m_WindowStart) / (double)Stopwatch.Frequency;
            return elapsed + predictedDurationSeconds > budget.GetSeconds(m_TargetFrameRate);
        }

        internal void Post(
            SendOrPostCallback callback,
            object state,
            SynchronizationContext context,
            Deferrer deferrer,
            CancellationToken cancellationToken
            )
        {
            if (callback == null)
                throw new ArgumentNullException(nameof(callback));
            lock (m_Lock)
                m_Queue.Enqueue(new WorkItem(callback, state, context, deferrer, cancellationToken));
        }

        /// <summary>
        /// Queues an await's continuation. It resumes under the <see cref="SynchronizationContext"/> current now, not
        /// whichever one is current when the pump runs, e.g. a blocking Editor import's.
        /// </summary>
        internal void Post(Action continuation, Deferrer deferrer, CancellationToken cancellationToken = default) =>
            Post(k_InvokeAction, continuation, SynchronizationContext.Current, deferrer, cancellationToken);

        internal void ResumeWhenCompleted(JobHandle handle, Action continuation, Deferrer deferrer)
        {
            lock (m_Lock)
                m_JobWaits.Add(new JobWait(handle, continuation, SynchronizationContext.Current, deferrer));
        }

        /// <summary>
        /// Opens a new budget window.
        /// </summary>
        internal void BeginWindow()
        {
            m_WindowStart = Stopwatch.GetTimestamp();
            m_TargetFrameRate = Application.targetFrameRate;
        }

        /// <summary>
        /// Opens a new budget window and runs the queued continuations that fit into it.
        /// </summary>
        internal void Pump()
        {
            BeginWindow();
            RunQueued();
        }

        /// <summary>
        /// Runs the queued continuations that fit into the current budget window.
        /// </summary>
        /// <remarks>
        /// Only continuations queued before the pump started run, like Unity's own context does. Anything they post
        /// waits for the next pump, so a loop yielding until the next frame yields the frame even without a budget.
        /// Safe to call re-entrantly, e.g. by a blocking Editor import started from a continuation.
        /// </remarks>
        internal void RunQueued()
        {
            Queue<WorkItem> batch;
            Queue<WorkItem> deferred;
            lock (m_Lock)
            {
                ResumeCompletedJobWaits();
                if (m_Queue.Count == 0)
                    return;
                batch = m_Queue;
                m_Queue = RentQueue();
                deferred = RentQueue();
            }

            var ranBounded = false;
            while (batch.TryDequeue(out var item))
            {
                if (MayRun(item, ref ranBounded))
                    Invoke(item);
                else
                    deferred.Enqueue(item);
            }

            lock (m_Lock)
            {
                if (deferred.Count > 0)
                {
                    while (m_Queue.TryDequeue(out var item))
                        deferred.Enqueue(item);
                    (m_Queue, deferred) = (deferred, m_Queue);
                }

                m_QueuePool.Push(batch);
                m_QueuePool.Push(deferred);
            }
        }

        Queue<WorkItem> RentQueue() => m_QueuePool.Count > 0 ? m_QueuePool.Pop() : new Queue<WorkItem>();

        bool MayRun(in WorkItem item, ref bool ranBounded)
        {
            var budget = item.Budget;
            if (budget.IsUnlimited || item.CancellationToken.IsCancellationRequested)
                return true;

            // The first bounded continuation of a window always runs, so a zero budget still makes progress.
            if (!ranBounded || !ShouldDefer(budget, 0f))
            {
                ranBounded = true;
                return true;
            }

            return false;
        }

        static void Invoke(in WorkItem item)
        {
            var previous = SynchronizationContext.Current;
            var switchContext = item.Context != null && !ReferenceEquals(previous, item.Context);
            if (switchContext)
                SynchronizationContext.SetSynchronizationContext(item.Context);
            try
            {
                item.Callback(item.State);
            }
            catch (Exception e)
            {
                // Reported like Unity's own context does, without dropping the rest of the batch.
                Debug.LogException(e);
            }
            finally
            {
                if (switchContext)
                    SynchronizationContext.SetSynchronizationContext(previous);
            }
        }

        // Caller holds m_Lock.
        void ResumeCompletedJobWaits()
        {
            var kept = 0;
            for (var i = 0; i < m_JobWaits.Count; i++)
            {
                var wait = m_JobWaits[i];
                if (wait.Handle.IsCompleted)
                    m_Queue.Enqueue(new WorkItem(k_InvokeAction, wait.Continuation, wait.Context, wait.Deferrer, default));
                else
                    m_JobWaits[kept++] = wait;
            }

            m_JobWaits.RemoveRange(kept, m_JobWaits.Count - kept);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void OnSubsystemRegistration()
        {
            s_MainThreadId = Thread.CurrentThread.ManagedThreadId;
            AttachToPlayerLoop();
        }

        static void BeginWindowFromPlayerLoop()
        {
            if (IsDrivenByPlayerLoop)
                Instance.BeginWindow();
        }

        static void RunQueuedFromPlayerLoop()
        {
            if (IsDrivenByPlayerLoop)
                Instance.RunQueued();
        }

        // Edit Mode is pumped by EditorApplication.update.
        static bool IsDrivenByPlayerLoop =>
#if UNITY_EDITOR
            Application.isPlaying;
#else
            true;
#endif

        static void AttachToPlayerLoop()
        {
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            if (!TryModifyUpdateSystems(ref loop, true))
            {
                Debug.LogError("glTFast could not find the PlayerLoop's Update phase. Deferred work will not resume.");
                return;
            }

            PlayerLoop.SetPlayerLoop(loop);
        }

        static void DetachFromPlayerLoop()
        {
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            if (TryModifyUpdateSystems(ref loop, false))
                PlayerLoop.SetPlayerLoop(loop);
        }

        static bool TryModifyUpdateSystems(ref PlayerLoopSystem loop, bool attach)
        {
            if (loop.subSystemList == null)
                return false;
            for (var i = 0; i < loop.subSystemList.Length; i++)
            {
                if (loop.subSystemList[i].type != typeof(Update))
                    continue;
                var systems = new List<PlayerLoopSystem>(loop.subSystemList[i].subSystemList ?? Array.Empty<PlayerLoopSystem>());
                systems.RemoveAll(system => system.type == typeof(BeginWindowSystem) || system.type == typeof(RunQueuedSystem));
                if (attach)
                {
                    systems.Insert(0, new PlayerLoopSystem { type = typeof(BeginWindowSystem), updateDelegate = BeginWindowFromPlayerLoop });

                    // Right after Unity resumes continuations posted to its own SynchronizationContext, so deferred
                    // work keeps running where it did before glTFast owned the pump.
                    var index = systems.FindIndex(system => system.type == typeof(Update.ScriptRunDelayedTasks));
                    systems.Insert(
                        index < 0 ? systems.Count : index + 1,
                        new PlayerLoopSystem { type = typeof(RunQueuedSystem), updateDelegate = RunQueuedFromPlayerLoop }
                        );
                }

                loop.subSystemList[i].subSystemList = systems.ToArray();
                return true;
            }

            return false;
        }

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        static void OnEditorLoad()
        {
            s_MainThreadId = Thread.CurrentThread.ManagedThreadId;
            UnityEditor.EditorApplication.update += PumpFromEditorUpdate;
            UnityEditor.EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload += DetachFromPlayerLoop;
        }

        static void PumpFromEditorUpdate()
        {
            if (!Application.isPlaying)
                Instance.Pump();
        }

        static void OnPlayModeStateChanged(UnityEditor.PlayModeStateChange change)
        {
            // The PlayerLoop outlives Play Mode, but its delegate would not survive the next domain reload.
            if (change == UnityEditor.PlayModeStateChange.ExitingPlayMode)
                DetachFromPlayerLoop();
        }
#endif

        struct BeginWindowSystem { }

        struct RunQueuedSystem { }

        readonly struct WorkItem
        {
            public readonly SendOrPostCallback Callback;
            public readonly object State;
            public readonly SynchronizationContext Context;
            public readonly CancellationToken CancellationToken;
            readonly Deferrer m_Deferrer;

            public WorkItem(
                SendOrPostCallback callback,
                object state,
                SynchronizationContext context,
                Deferrer deferrer,
                CancellationToken cancellationToken
                )
            {
                Callback = callback;
                State = state;
                Context = context;
                m_Deferrer = deferrer;
                CancellationToken = cancellationToken;
            }

            public FrameBudget Budget => m_Deferrer?.Budget ?? FrameBudget.Default;
        }

        readonly struct JobWait
        {
            public readonly JobHandle Handle;
            public readonly Action Continuation;
            public readonly SynchronizationContext Context;
            public readonly Deferrer Deferrer;

            public JobWait(JobHandle handle, Action continuation, SynchronizationContext context, Deferrer deferrer)
            {
                Handle = handle;
                Continuation = continuation;
                Context = context;
                Deferrer = deferrer;
            }
        }

        /// <summary>
        /// Continues right away while the budget allows, otherwise once a later window has room.
        /// </summary>
        internal readonly struct YieldAwaitable : ICriticalNotifyCompletion
        {
            readonly Deferrer m_Deferrer;
            readonly float m_PredictedDurationSeconds;
            readonly CancellationToken m_CancellationToken;

            public YieldAwaitable(Deferrer deferrer, float predictedDurationSeconds, CancellationToken cancellationToken)
            {
                m_Deferrer = deferrer;
                m_PredictedDurationSeconds = predictedDurationSeconds;
                m_CancellationToken = cancellationToken;
            }

            public YieldAwaitable GetAwaiter() => this;

            public bool IsCompleted
            {
                get
                {
                    var scheduler = m_Deferrer.Scheduler;
                    return !scheduler.IsMainThread
                        || !scheduler.ShouldDefer(m_Deferrer.Budget, m_PredictedDurationSeconds);
                }
            }

            public void GetResult() { }

            public void OnCompleted(Action continuation) =>
                m_Deferrer.Scheduler.Post(continuation, m_Deferrer, m_CancellationToken);

            public void UnsafeOnCompleted(Action continuation) => OnCompleted(continuation);
        }

        /// <summary>
        /// Continues once a job completed, checked by the pump rather than by a continuation per frame.
        /// </summary>
        internal readonly struct JobAwaitable : ICriticalNotifyCompletion
        {
            readonly Deferrer m_Deferrer;
            readonly JobHandle m_Handle;

            public JobAwaitable(Deferrer deferrer, JobHandle handle)
            {
                m_Deferrer = deferrer;
                m_Handle = handle;
            }

            public JobAwaitable GetAwaiter() => this;

            public bool IsCompleted => m_Handle.IsCompleted;

            public void GetResult() => m_Handle.Complete();

            public void OnCompleted(Action continuation) =>
                m_Deferrer.Scheduler.ResumeWhenCompleted(m_Handle, continuation, m_Deferrer);

            public void UnsafeOnCompleted(Action continuation) => OnCompleted(continuation);
        }
    }
}
