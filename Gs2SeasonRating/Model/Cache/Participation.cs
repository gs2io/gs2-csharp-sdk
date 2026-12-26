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

namespace Gs2.Gs2SeasonRating.Model.Cache
{
    public static partial class ParticipationExt
    {
        public static string CacheParentKey(
            this Participation self,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "seasonRating",
                namespaceName,
                userId,
                timeOffset?.ToString() ?? "0",
                "Participation"
            );
        }

        public static string CacheKey(
            this Participation self,
            string seasonName
        ) {
            return string.Join(
                ":",
                seasonName
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<Participation> FetchFuture(
            this Participation self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string seasonName,
            int? timeOffset,
            Func<IFuture<Participation>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<Participation> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as Participation).PutCache(
                            cache,
                            namespaceName,
                            userId,
                            seasonName,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "participation") {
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
                    seasonName,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<Participation>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<Participation> FetchAsync(
#else
        public static async Task<Participation> FetchAsync(
#endif
            this Participation self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string seasonName,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<Participation>> fetchImpl
#else
            Func<Task<Participation>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    userId,
                    seasonName,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as Participation).PutCache(
                    cache,
                    namespaceName,
                    userId,
                    seasonName,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "participation") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<Participation, bool> GetCache(
            this Participation self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string seasonName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            return cache.Get<Participation>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    seasonName
                )
            );
        }

        public static void PutCache(
            this Participation self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string seasonName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            var (value, find) = cache.Get<Participation>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    seasonName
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
                    seasonName
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this Participation self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            self.PutCache(
                cache,
                namespaceName,
                userId,
                self.SeasonName,
                timeOffset
            );
            return self.CacheParentKey(
                namespaceName,
                userId,
                timeOffset
            );
        }

        public static void DeleteCache(
            this Participation self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string seasonName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Delete<Participation>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    seasonName
                )
            );
        }

        public static void ListSubscribe(
            this Participation self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            Action<Participation[]> callback
        ) {
            cache.ListSubscribe<Participation>(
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
            this Participation self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<Participation>(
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