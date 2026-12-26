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
    public static partial class IgnoreUserExt
    {
        public static string CacheParentKey(
            this IgnoreUser self,
            string namespaceName,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "ranking2",
                namespaceName,
                timeOffset?.ToString() ?? "0",
                "IgnoreUser"
            );
        }

        public static string CacheKey(
            this IgnoreUser self,
            string userId
        ) {
            return string.Join(
                ":",
                userId
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<IgnoreUser> FetchFuture(
            this IgnoreUser self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            Func<IFuture<IgnoreUser>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<IgnoreUser> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as IgnoreUser).PutCache(
                            cache,
                            namespaceName,
                            userId,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "ignoreUser") {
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
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<IgnoreUser>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<IgnoreUser> FetchAsync(
#else
        public static async Task<IgnoreUser> FetchAsync(
#endif
            this IgnoreUser self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<IgnoreUser>> fetchImpl
#else
            Func<Task<IgnoreUser>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    userId,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as IgnoreUser).PutCache(
                    cache,
                    namespaceName,
                    userId,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "ignoreUser") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<IgnoreUser, bool> GetCache(
            this IgnoreUser self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            return cache.Get<IgnoreUser>(
                self.CacheParentKey(
                    namespaceName,
                    timeOffset
                ),
                self.CacheKey(
                    userId
                )
            );
        }

        public static void PutCache(
            this IgnoreUser self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Put(
                self.CacheParentKey(
                    namespaceName,
                    timeOffset
                ),
                self.CacheKey(
                    userId
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this IgnoreUser self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            self.PutCache(
                cache,
                namespaceName,
                userId,
                timeOffset
            );
            return self.CacheParentKey(
                namespaceName,
                timeOffset
            );
        }

        public static void DeleteCache(
            this IgnoreUser self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Delete<IgnoreUser>(
                self.CacheParentKey(
                    namespaceName,
                    timeOffset
                ),
                self.CacheKey(
                    userId
                )
            );
        }

        public static void ListSubscribe(
            this IgnoreUser self,
            CacheDatabase cache,
            string namespaceName,
            int? timeOffset,
            Action<IgnoreUser[]> callback
        ) {
            cache.ListSubscribe<IgnoreUser>(
                self.CacheParentKey(
                    namespaceName,
                    timeOffset
                ),
                callback,
                () => {}
            );
        }

        public static void ListUnsubscribe(
            this IgnoreUser self,
            CacheDatabase cache,
            string namespaceName,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<IgnoreUser>(
                self.CacheParentKey(
                    namespaceName,
                    timeOffset
                ),
                callbackId
            );
        }
    }
}