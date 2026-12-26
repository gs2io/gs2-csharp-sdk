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
    public static partial class ClusterRankingDataExt
    {
        public static string CacheParentKey(
            this ClusterRankingData self,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "ranking2",
                namespaceName,
                rankingName,
                clusterName,
                season.ToString(),
                timeOffset?.ToString() ?? "0",
                "ClusterRankingData"
            );
        }

        public static string CacheKey(
            this ClusterRankingData self,
            string scorerUserId
        ) {
            return string.Join(
                ":",
                scorerUserId
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<ClusterRankingData> FetchFuture(
            this ClusterRankingData self,
            CacheDatabase cache,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            string scorerUserId,
            int? timeOffset,
            Func<IFuture<ClusterRankingData>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<ClusterRankingData> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as ClusterRankingData).PutCache(
                            cache,
                            namespaceName,
                            rankingName,
                            clusterName,
                            season,
                            scorerUserId,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "clusterRankingData") {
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
                    scorerUserId,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<ClusterRankingData>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<ClusterRankingData> FetchAsync(
#else
        public static async Task<ClusterRankingData> FetchAsync(
#endif
            this ClusterRankingData self,
            CacheDatabase cache,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            string scorerUserId,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<ClusterRankingData>> fetchImpl
#else
            Func<Task<ClusterRankingData>> fetchImpl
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
                    scorerUserId,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as ClusterRankingData).PutCache(
                    cache,
                    namespaceName,
                    rankingName,
                    clusterName,
                    season,
                    scorerUserId,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "clusterRankingData") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<ClusterRankingData, bool> GetCache(
            this ClusterRankingData self,
            CacheDatabase cache,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            string scorerUserId,
            int? timeOffset
        ) {
            return cache.Get<ClusterRankingData>(
                self.CacheParentKey(
                    namespaceName,
                    rankingName,
                    clusterName,
                    season,
                    timeOffset
                ),
                self.CacheKey(
                    scorerUserId
                )
            );
        }

        public static void PutCache(
            this ClusterRankingData self,
            CacheDatabase cache,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            string scorerUserId,
            int? timeOffset
        ) {
            var (value, find) = cache.Get<ClusterRankingData>(
                self.CacheParentKey(
                    namespaceName,
                    rankingName,
                    clusterName,
                    season,
                    timeOffset
                ),
                self.CacheKey(
                    scorerUserId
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
                    rankingName,
                    clusterName,
                    season,
                    timeOffset
                ),
                self.CacheKey(
                    scorerUserId
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this ClusterRankingData self,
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
                self.UserId,
                timeOffset
            );
            return self.CacheParentKey(
                namespaceName,
                self.RankingName,
                self.ClusterName,
                self.Season,
                timeOffset
            );
        }

        public static void DeleteCache(
            this ClusterRankingData self,
            CacheDatabase cache,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            string scorerUserId,
            int? timeOffset
        ) {
            cache.Delete<ClusterRankingData>(
                self.CacheParentKey(
                    namespaceName,
                    rankingName,
                    clusterName,
                    season,
                    timeOffset
                ),
                self.CacheKey(
                    scorerUserId
                )
            );
        }

        public static void ListSubscribe(
            this ClusterRankingData self,
            CacheDatabase cache,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            int? timeOffset,
            Action<ClusterRankingData[]> callback
        ) {
            cache.ListSubscribe<ClusterRankingData>(
                self.CacheParentKey(
                    namespaceName,
                    rankingName,
                    clusterName,
                    season,
                    timeOffset
                ),
                callback,
                () => {}
            );
        }

        public static void ListUnsubscribe(
            this ClusterRankingData self,
            CacheDatabase cache,
            string namespaceName,
            string rankingName,
            string clusterName,
            long? season,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<ClusterRankingData>(
                self.CacheParentKey(
                    namespaceName,
                    rankingName,
                    clusterName,
                    season,
                    timeOffset
                ),
                callbackId
            );
        }
    }
}