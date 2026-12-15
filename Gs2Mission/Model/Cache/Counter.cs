/*
 * Copyright 2016 Game Server Services, Inc. or its affiliates. All Rights
 * Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License").
 * You may not use this file except in compliance with the License.
 * A copy of the License is located at
 *
 *  http://www.apache.org/licenses/LICENSE-2.0
 *
 * or in the "license" file accompanying this file. This file is distributed
 * on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
 * express or implied. See the License for the specific language governing
 * permissions and limitations under the License.
 * deny overwrite
 */

// ReSharper disable ConvertSwitchStatementToSwitchExpression

#pragma warning disable CS0618 // Obsolete with a message
#pragma warning disable CS1522 // Empty switch block

using System;
using Gs2.Core.Domain;
using Gs2.Core.Net;
using Gs2.Core.Util;
#if UNITY_2017_1_OR_NEWER
using System.Collections;
#endif
#if GS2_ENABLE_UNITASK
using Cysharp.Threading;
using Cysharp.Threading.Tasks;
#else
using System.Threading;
using System.Threading.Tasks;
#endif

namespace Gs2.Gs2Mission.Model.Cache
{
    public static partial class CounterExt
    {
        public static string CacheParentKey(
            this Counter self,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "mission",
                namespaceName,
                userId,
                timeOffset?.ToString() ?? "0",
                "Counter"
            );
        }

        public static string CacheKey(
            this Counter self,
            string counterName
        ) {
            return string.Join(
                ":",
                counterName
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<Counter> FetchFuture(
            this Counter self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string counterName,
            int? timeOffset,
            Func<IFuture<Counter>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<Counter> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as Counter).PutCache(
                            cache,
                            namespaceName,
                            userId,
                            counterName,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "counter") {
                            self.OnComplete(default);
                            yield break;
                        }
                    }
                    self.OnError(future.Error);
                    yield break;
                }
                var item = future.Result;
                item.PutCache(
                    cache,
                    namespaceName,
                    userId,
                    counterName,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<Counter>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<Counter> FetchAsync(
#else
        public static async Task<Counter> FetchAsync(
#endif
            this Counter self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string counterName,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<Counter>> fetchImpl
#else
            Func<Task<Counter>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    userId,
                    counterName,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as Counter).PutCache(
                    cache,
                    namespaceName,
                    userId,
                    counterName,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "counter") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<Counter, bool> GetCache(
            this Counter self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string counterName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            return cache.Get<Counter>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    counterName
                )
            );
        }

        public static void PutCache(
            this Counter self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string counterName,
            int? timeOffset
/* diff +++ start */
            , bool keepCompletes = false
/* diff +++ end */
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            var (value, find) = cache.Get<Counter>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    counterName
                )
            );
            if (find && value?.CreatedAt != null && self?.CreatedAt != null &&
                value.Revision != null && self.Revision != null &&
                value.CreatedAt != self.CreatedAt) {
                if (value.CreatedAt > self.CreatedAt) {
                    return;
                }
                // A recreated model starts a separate revision sequence.
                find = false;
            }
/* diff --- start
            if (find && (value?.Revision ?? -1) > (self?.Revision ?? -1) && (self?.Revision ?? -1) > (value?.CreatedAt != null && value.CreatedAt == self?.CreatedAt ? 0 : 1)) {
                return;
            }
            if (find && (value?.Revision ?? -1) == (self?.Revision ?? -1)) {
 diff --- end */
            if (find && (value?.Revision ?? 0) > (self?.Revision ?? 0) && (self?.Revision ?? 0) > (value?.CreatedAt != null && value.CreatedAt == self?.CreatedAt ? 0 : 1)) { /* diff +++ */
                return;
            }
            cache.Put(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    counterName
                ),
                self,
                UnixTime.ToUnixTime(DateTime.Now) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
/* diff +++ start */
            );
            if (keepCompletes) {
                return;
            }
            cache.ClearListCache<Complete>(
                (null as Complete).CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                )
/* diff +++ end */
            );
        }

        public static string PutUserData(
            this Counter self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            self.PutCache(
                cache,
                namespaceName,
                userId,
                self.Name,
                timeOffset
/* diff +++ start */
                // The bulk load carries the completes as well, in either order.
                , keepCompletes: true
/* diff +++ end */
            );
            return self.CacheParentKey(
                namespaceName,
                userId,
                timeOffset
            );
        }

        public static void DeleteCache(
            this Counter self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string counterName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Delete<Counter>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    counterName
                )
            );
        }

        public static void ListSubscribe(
            this Counter self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            Action<Counter[]> callback
        ) {
            cache.ListSubscribe<Counter>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                callback,
                () => {}
            );
        }

        public static void ListUnsubscribe(
            this Counter self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<Counter>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                callbackId
            );
        }
    }
}