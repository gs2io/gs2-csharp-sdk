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

namespace Gs2.Gs2GlobalCounter.Model.Cache
{
    public static partial class ContributionExt
    {
        public static string CacheParentKey(
            this Contribution self,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "globalCounter",
                namespaceName,
                userId,
                timeOffset?.ToString() ?? "0",
                "Contribution"
            );
        }

        public static string CacheKey(
            this Contribution self,
            string counterName,
            string targetId,
            long? season
        ) {
            return string.Join(
                ":",
                counterName,
                targetId,
                season.ToString()
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<Contribution> FetchFuture(
            this Contribution self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string counterName,
            string targetId,
            long? season,
            int? timeOffset,
            Func<IFuture<Contribution>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<Contribution> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as Contribution).PutCache(
                            cache,
                            namespaceName,
                            userId,
                            counterName,
                            targetId,
                            season,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "contribution") {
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
                    targetId,
                    season,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<Contribution>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<Contribution> FetchAsync(
#else
        public static async Task<Contribution> FetchAsync(
#endif
            this Contribution self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string counterName,
            string targetId,
            long? season,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<Contribution>> fetchImpl
#else
            Func<Task<Contribution>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    userId,
                    counterName,
                    targetId,
                    season,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as Contribution).PutCache(
                    cache,
                    namespaceName,
                    userId,
                    counterName,
                    targetId,
                    season,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "contribution") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<Contribution, bool> GetCache(
            this Contribution self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string counterName,
            string targetId,
            long? season,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            return cache.Get<Contribution>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    counterName,
                    targetId,
                    season
                )
            );
        }

        public static void PutCache(
            this Contribution self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string counterName,
            string targetId,
            long? season,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            var (value, find) = cache.Get<Contribution>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    counterName,
                    targetId,
                    season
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
            if (find && (value?.Revision ?? -1) > (self?.Revision ?? -1) && (self?.Revision ?? -1) > (value?.CreatedAt != null && value.CreatedAt == self?.CreatedAt ? 0 : 1)) {
                return;
            }
            if (find && (value?.Revision ?? -1) == (self?.Revision ?? -1)) {
                return;
            }
            cache.Put(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    counterName,
                    targetId,
                    season
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this Contribution self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            self.PutCache(
                cache,
                namespaceName,
                userId,
                self.CounterName,
                self.TargetId,
                self.Season,
                timeOffset
            );
            return self.CacheParentKey(
                namespaceName,
                userId,
                timeOffset
            );
        }

        public static void DeleteCache(
            this Contribution self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string counterName,
            string targetId,
            long? season,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Delete<Contribution>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    counterName,
                    targetId,
                    season
                )
            );
        }

        public static void ListSubscribe(
            this Contribution self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            Action<Contribution[]> callback
        ) {
            cache.ListSubscribe<Contribution>(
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
            this Contribution self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<Contribution>(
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