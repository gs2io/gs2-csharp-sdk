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

namespace Gs2.Gs2Ranking2.Model.Cache
{
    public static partial class ClusterRankingScoreExt
    {
        public static string CacheParentKey(
            this ClusterRankingScore self,
            string namespaceName,
            string userId,
            string rankingName,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "ranking2",
                namespaceName,
                userId,
                rankingName,
                timeOffset?.ToString() ?? "0",
                "ClusterRankingScore"
            );
        }

        public static string CacheKey(
            this ClusterRankingScore self,
            string clusterName,
            long? season,
            string userId
        ) {
            return string.Join(
                ":",
                clusterName,
                season.ToString(),
                userId
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<ClusterRankingScore> FetchFuture(
            this ClusterRankingScore self,
            CacheDatabase cache,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            string userId,
            int? timeOffset,
            Func<IFuture<ClusterRankingScore>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<ClusterRankingScore> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as ClusterRankingScore).PutCache(
                            cache,
                            namespaceName,
                            rankingName,
                            clusterName,
                            season,
                            userId,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "clusterRankingScore") {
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
                    rankingName,
                    clusterName,
                    season,
                    userId,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<ClusterRankingScore>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<ClusterRankingScore> FetchAsync(
#else
        public static async Task<ClusterRankingScore> FetchAsync(
#endif
            this ClusterRankingScore self,
            CacheDatabase cache,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            string userId,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<ClusterRankingScore>> fetchImpl
#else
            Func<Task<ClusterRankingScore>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    rankingName,
                    clusterName,
                    season,
                    userId,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as ClusterRankingScore).PutCache(
                    cache,
                    namespaceName,
                    rankingName,
                    clusterName,
                    season,
                    userId,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "clusterRankingScore") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<ClusterRankingScore, bool> GetCache(
            this ClusterRankingScore self,
            CacheDatabase cache,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            string userId,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            return cache.GetOrKnownAbsent<ClusterRankingScore>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    rankingName,
                    timeOffset
                ),
                self.CacheKey(
                    clusterName,
                    season,
                    userId
                ),
                season != null && clusterName?.Contains("{") != true
            );
        }

        public static void PutCache(
            this ClusterRankingScore self,
            CacheDatabase cache,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            string userId,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            var (value, find) = cache.Get<ClusterRankingScore>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    rankingName,
                    timeOffset
                ),
                self.CacheKey(
                    clusterName,
                    season,
                    userId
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
                    rankingName,
                    timeOffset
                ),
                self.CacheKey(
                    clusterName,
                    season,
                    userId
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this ClusterRankingScore self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            self.PutCache(
                cache,
                namespaceName,
                self.RankingName,
                self.ClusterName,
                self.Season,
                userId,
                timeOffset
            );
            return self.CacheParentKey(
                namespaceName,
                userId,
                self.RankingName,
                timeOffset
            );
        }

        public static void DeleteCache(
            this ClusterRankingScore self,
            CacheDatabase cache,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            string userId,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Delete<ClusterRankingScore>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    rankingName,
                    timeOffset
                ),
                self.CacheKey(
                    clusterName,
                    season,
                    userId
                )
            );
        }

        public static void ListSubscribe(
            this ClusterRankingScore self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string rankingName,
            int? timeOffset,
            Action<ClusterRankingScore[]> callback
        ) {
            cache.ListSubscribe<ClusterRankingScore>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    rankingName,
                    timeOffset
                ),
                callback,
                () => {}
            );
        }

        public static void ListUnsubscribe(
            this ClusterRankingScore self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string rankingName,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<ClusterRankingScore>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    rankingName,
                    timeOffset
                ),
                callbackId
            );
        }
    }
}