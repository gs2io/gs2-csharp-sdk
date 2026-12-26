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

namespace Gs2.Gs2Quest.Model.Cache
{
    public static partial class CompletedQuestListExt
    {
        public static string CacheParentKey(
            this CompletedQuestList self,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "quest",
                namespaceName,
                userId,
                timeOffset?.ToString() ?? "0",
                "CompletedQuestList"
            );
        }

        public static string CacheKey(
            this CompletedQuestList self,
            string questGroupName
        ) {
            return string.Join(
                ":",
                questGroupName
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<CompletedQuestList> FetchFuture(
            this CompletedQuestList self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string questGroupName,
            int? timeOffset,
            Func<IFuture<CompletedQuestList>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<CompletedQuestList> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as CompletedQuestList).PutCache(
                            cache,
                            namespaceName,
                            userId,
                            questGroupName,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "completedQuestList") {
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
                    questGroupName,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<CompletedQuestList>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<CompletedQuestList> FetchAsync(
#else
        public static async Task<CompletedQuestList> FetchAsync(
#endif
            this CompletedQuestList self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string questGroupName,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<CompletedQuestList>> fetchImpl
#else
            Func<Task<CompletedQuestList>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    userId,
                    questGroupName,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as CompletedQuestList).PutCache(
                    cache,
                    namespaceName,
                    userId,
                    questGroupName,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "completedQuestList") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<CompletedQuestList, bool> GetCache(
            this CompletedQuestList self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string questGroupName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            return cache.Get<CompletedQuestList>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    questGroupName
                )
            );
        }

        public static void PutCache(
            this CompletedQuestList self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string questGroupName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            var (value, find) = cache.Get<CompletedQuestList>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    questGroupName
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
                    questGroupName
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this CompletedQuestList self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            self.PutCache(
                cache,
                namespaceName,
                userId,
                self.QuestGroupName,
                timeOffset
            );
            return self.CacheParentKey(
                namespaceName,
                userId,
                timeOffset
            );
        }

        public static void DeleteCache(
            this CompletedQuestList self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string questGroupName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Delete<CompletedQuestList>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    questGroupName
                )
            );
        }

        public static void ListSubscribe(
            this CompletedQuestList self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            Action<CompletedQuestList[]> callback
        ) {
            cache.ListSubscribe<CompletedQuestList>(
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
            this CompletedQuestList self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<CompletedQuestList>(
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