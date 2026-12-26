using System;
using System.Collections.Generic;
using System.Diagnostics;
using Gs2.Core.Util;
#if GS2_ENABLE_UNITASK
using Cysharp.Threading.Tasks;
#else
using System.Threading.Tasks;
#endif

namespace Gs2.Core.Domain
{
    /// <summary>
    /// Lets a wait for the result of an automatic execution end as soon as its completion notification arrives.
    /// </summary>
    internal sealed class CompletionSignals
    {
        private readonly object _syncRoot = new object();
        private readonly Dictionary<string, List<Waiter>> _waiters = new Dictionary<string, List<Waiter>>();

        internal static string TransactionKey(string transactionId) => "transaction:" + transactionId;

        internal static string JobKey(string namespaceName, string jobName) => "job:" + namespaceName + ":" + jobName;

        // Register before asking for the result, so that a notification that arrives in the meantime is not missed.
        internal Waiter Register(string key)
        {
            var waiter = new Waiter(this, key);
            lock (_syncRoot)
            {
                if (!_waiters.TryGetValue(key, out var waiters))
                {
                    _waiters[key] = waiters = new List<Waiter>();
                }
                waiters.Add(waiter);
            }
            return waiter;
        }

        internal void Notify(string key)
        {
            List<Waiter> waiters;
            lock (_syncRoot)
            {
                if (!_waiters.TryGetValue(key, out waiters))
                {
                    return;
                }
                _waiters.Remove(key);
            }
            foreach (var waiter in waiters)
            {
                waiter.Complete();
            }
        }

        private void Remove(string key, Waiter waiter)
        {
            lock (_syncRoot)
            {
                if (_waiters.TryGetValue(key, out var waiters) && waiters.Remove(waiter) && waiters.Count == 0)
                {
                    _waiters.Remove(key);
                }
            }
        }

        internal sealed class Waiter : IDisposable
        {
            private readonly CompletionSignals _owner;
            private readonly string _key;
#if UNITY_2017_1_OR_NEWER
            private volatile bool _completed;
#else
            private readonly TaskCompletionSource<bool> _completed =
                new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
#endif

            internal Waiter(CompletionSignals owner, string key)
            {
                _owner = owner;
                _key = key;
            }

#if UNITY_2017_1_OR_NEWER
            internal void Complete() => _completed = true;

            // Looked at once per frame, because timers and the thread pool are not available on WebGL.
    #if GS2_ENABLE_UNITASK
            internal async UniTask WaitAsync(int timeoutMilliseconds)
    #else
            internal async Task WaitAsync(int timeoutMilliseconds)
    #endif
            {
                var timer = Stopwatch.StartNew();
                while (!_completed && timer.ElapsedMilliseconds < timeoutMilliseconds)
                {
                    await TaskUtilities.PollAsync();
                }
            }
#else
            internal void Complete() => _completed.TrySetResult(true);

            internal async Task WaitAsync(int timeoutMilliseconds)
            {
                using var timer = new System.Threading.CancellationTokenSource();
                await Task.WhenAny(_completed.Task, Task.Delay(timeoutMilliseconds, timer.Token));
                timer.Cancel();
            }
#endif

            public void Dispose() => _owner.Remove(_key, this);
        }
    }
}
