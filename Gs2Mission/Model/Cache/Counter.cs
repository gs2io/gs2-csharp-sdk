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
using Gs2.Core.Model; /* diff +++ */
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
            int? timeOffset,
            bool keepCompletes = false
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
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
            // A standalone counter cannot say which groups changed.
            if (!keepCompletes) {
                cache.ClearListCache<Complete>((null as Complete).CacheParentKey(namespaceName, userId, timeOffset));
            }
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
                timeOffset,
                keepCompletes: true
            );
            return self.CacheParentKey(
                namespaceName,
                userId,
                timeOffset
            );
        }

/* diff +++ start */
        // 一覧に無いと分かっていて、カウンターモデルもキャッシュにあれば、GetCounter と同じ 0 の値をキャッシュに入れて返す。分からなければ null
        internal static Counter PutKnownZero(
            this Counter self,
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            string userId,
            string counterName,
            int? timeOffset
        ) {
            if (userId == null || string.IsNullOrEmpty(counterName) || string.IsNullOrEmpty(gs2.RestSession?.OwnerId)) {
                return null;
            }
            var model = (null as CounterModel).GetCache(gs2.Cache, namespaceName, counterName, null).Item1;
            if (model?.Scopes == null) {
                return null;
            }
            var now = ResetTiming.Now(timeOffset);
            var values = new ScopedValue[model.Scopes.Length];
            for (var i = 0; i < values.Length; i++) {
                var scope = model.Scopes[i];
                long? nextResetAt = null;
                if (!string.IsNullOrEmpty(scope.ResetType)) {
                    nextResetAt = ResetTiming.Next(now, scope.ResetType, scope.ResetDayOfMonth, scope.ResetDayOfWeek, scope.ResetHour, scope.AnchorTimestamp, scope.Days);
                    if (nextResetAt == null) {
                        return null;
                    }
                }
                values[i] = new ScopedValue()
                    .WithScopeType(string.IsNullOrEmpty(scope.ScopeType) ? "resetTiming" : scope.ScopeType)
                    .WithResetType(scope.ResetType)
                    .WithConditionName(scope.ConditionName)
                    .WithValue(0)
                    .WithNextResetAt(nextResetAt)
                    .WithUpdatedAt(now);
            }
            var item = new Counter()
                .WithCounterId($"grn:gs2:{gs2.RestSession.Region.DisplayName()}:{gs2.RestSession.OwnerId}:mission:{namespaceName}:user:{userId}:counter:{counterName}")
                .WithUserId(userId)
                .WithName(counterName)
                .WithValues(values)
                .WithRevision(0);
            return gs2.Cache.PutIfKnownAbsent(
                self.CacheParentKey(namespaceName, userId, timeOffset),
                self.CacheKey(counterName),
                item
            ) ? item : null;
        }
/* diff +++ end */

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