using System;
using System.Collections.Generic;
using System.Threading;
#if GS2_ENABLE_UNITASK
using Cysharp.Threading.Tasks;
#else
using System.Threading.Tasks;
#endif

namespace Gs2.Core.Domain
{
    /// <summary>
    /// Loads the results of completed automatic executions into the cache at the same time, so that applying them
    /// one by one, in the order they were notified, does not wait for a request each.
    /// </summary>
    internal static class CompletedResults
    {
        private const int MaxConcurrentRequests = 8;

#if GS2_ENABLE_UNITASK
        internal static async UniTask PrefetchAsync<TNotification, TResult>(
            IReadOnlyList<TNotification> notifications,
            Func<TNotification, UniTask<TResult>> fetch
#else
        internal static async Task PrefetchAsync<TNotification, TResult>(
            IReadOnlyList<TNotification> notifications,
            Func<TNotification, Task<TResult>> fetch
#endif
        )
        {
            if (notifications.Count < 2)
            {
                return;
            }

            var next = -1;
            var failed = false;

#if GS2_ENABLE_UNITASK
            async UniTask FetchRemainingAsync()
#else
            async Task FetchRemainingAsync()
#endif
            {
                while (!Volatile.Read(ref failed))
                {
                    var index = Interlocked.Increment(ref next);
                    if (index >= notifications.Count)
                    {
                        return;
                    }
                    try
                    {
                        await fetch(notifications[index]);
                    }
                    catch (System.Exception)
                    {
                        // The caller asks again for what is not in the cache, and handles the error in its turn.
                        Volatile.Write(ref failed, true);
                    }
                }
            }

#if GS2_ENABLE_UNITASK
            var workers = new UniTask[Math.Min(MaxConcurrentRequests, notifications.Count)];
#else
            var workers = new Task[Math.Min(MaxConcurrentRequests, notifications.Count)];
#endif
            for (var i = 0; i < workers.Length; i++)
            {
                workers[i] = FetchRemainingAsync();
            }
#if GS2_ENABLE_UNITASK
            await UniTask.WhenAll(workers);
#else
            await Task.WhenAll(workers);
#endif
        }
    }
}
