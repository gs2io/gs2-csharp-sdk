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
 *
 * deny overwrite
 */

// ReSharper disable ConvertSwitchStatementToSwitchExpression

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

namespace Gs2.Gs2Schedule.Model.Cache
{
    public static partial class RepeatScheduleExt
    {
        public static string CacheParentKey(
            this RepeatSchedule self,
            string namespaceName,
            string userId,
            bool isInSchedule
        ) {
            return self.CacheParentKey(
                namespaceName,
                userId,
                isInSchedule,
                null
            );
        }

        public static string CacheParentKey(
            this RepeatSchedule self,
            string namespaceName,
            string userId,
            bool isInSchedule,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "schedule",
                namespaceName,
                userId,
                isInSchedule.ToString(),
                timeOffset?.ToString() ?? "0",
                "RepeatSchedule"
            );
        }

        public static string CacheKey(
            this RepeatSchedule self,
            string eventName
        ) {
            return string.Join(
                ":",
                eventName
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<RepeatSchedule> FetchFuture(
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string eventName,
            bool isInSchedule,
            Func<IFuture<RepeatSchedule>> fetchImpl
        ) => self.FetchFuture(
            cache,
            namespaceName,
            userId,
            eventName,
            isInSchedule,
            null,
            fetchImpl
        );

        public static IFuture<RepeatSchedule> FetchFuture(
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string eventName,
            bool isInSchedule,
            int? timeOffset,
            Func<IFuture<RepeatSchedule>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<RepeatSchedule> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as RepeatSchedule).PutCache(
                            cache,
                            namespaceName,
                            userId,
                            eventName,
                            isInSchedule,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "event") {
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
                    eventName,
                    isInSchedule,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<RepeatSchedule>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<RepeatSchedule> FetchAsync(
#else
        public static async Task<RepeatSchedule> FetchAsync(
#endif
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string eventName,
            bool isInSchedule,
#if GS2_ENABLE_UNITASK
            Func<UniTask<RepeatSchedule>> fetchImpl
#else
            Func<Task<RepeatSchedule>> fetchImpl
#endif
        ) {
            return await self.FetchAsync(
                cache,
                namespaceName,
                userId,
                eventName,
                isInSchedule,
                null,
                fetchImpl
            );
        }

#if GS2_ENABLE_UNITASK
        public static async UniTask<RepeatSchedule> FetchAsync(
#else
        public static async Task<RepeatSchedule> FetchAsync(
#endif
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string eventName,
            bool isInSchedule,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<RepeatSchedule>> fetchImpl
#else
            Func<Task<RepeatSchedule>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    userId,
                    eventName,
                    isInSchedule,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as RepeatSchedule).PutCache(
                    cache,
                    namespaceName,
                    userId,
                    eventName,
                    isInSchedule,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "event") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<RepeatSchedule, bool> GetCache(
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string eventName,
            bool isInSchedule
        ) {
            return self.GetCache(
                cache,
                namespaceName,
                userId,
                eventName,
                isInSchedule,
                null
            );
        }

        public static Tuple<RepeatSchedule, bool> GetCache(
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string eventName,
            bool isInSchedule,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            return cache.Get<RepeatSchedule>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    isInSchedule,
                    timeOffset
                ),
                self.CacheKey(
                    eventName
                )
            );
        }

        public static void PutCache(
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string eventName,
            bool isInSchedule
        ) {
            self.PutCache(
                cache,
                namespaceName,
                userId,
                eventName,
                isInSchedule,
                null
            );
        }

        public static void PutCache(
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string eventName,
            bool isInSchedule,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Put(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    isInSchedule,
                    timeOffset
                ),
                self.CacheKey(
                    eventName
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static void DeleteCache(
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string eventName
        ) {
            self.DeleteCache(
                cache,
                namespaceName,
                userId,
                eventName,
                null
            );
        }

        public static void DeleteCache(
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string eventName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Delete<RepeatSchedule>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    false,
                    timeOffset
                ),
                self.CacheKey(
                    eventName
                )
            );
            cache.Delete<RepeatSchedule>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    true,
                    timeOffset
                ),
                self.CacheKey(
                    eventName
                )
            );
        }

        public static void ListSubscribe(
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            bool isInSchedule,
            Action<RepeatSchedule[]> callback
        ) {
            self.ListSubscribe(
                cache,
                namespaceName,
                userId,
                isInSchedule,
                null,
                callback
            );
        }

        public static void ListSubscribe(
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            bool isInSchedule,
            int? timeOffset,
            Action<RepeatSchedule[]> callback
        ) {
            cache.ListSubscribe<RepeatSchedule>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    isInSchedule,
                    timeOffset
                ),
                callback,
                () => {}
            );
        }

        public static void ListUnsubscribe(
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            bool isInSchedule,
            ulong callbackId
        ) {
            self.ListUnsubscribe(
                cache,
                namespaceName,
                userId,
                isInSchedule,
                null,
                callbackId
            );
        }

        public static void ListUnsubscribe(
            this RepeatSchedule self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            bool isInSchedule,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<RepeatSchedule>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    isInSchedule,
                    timeOffset
                ),
                callbackId
            );
        }
    }
}
