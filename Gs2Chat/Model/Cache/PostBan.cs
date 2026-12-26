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

namespace Gs2.Gs2Chat.Model.Cache
{
    public static partial class PostBanExt
    {
        public static string CacheParentKey(
            this PostBan self,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "chat",
                namespaceName,
                userId,
                timeOffset?.ToString() ?? "0",
                "PostBan"
            );
        }

        public static string CacheKey(
            this PostBan self,
            string postBanName
        ) {
            return string.Join(
                ":",
                postBanName
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<PostBan> FetchFuture(
            this PostBan self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string postBanName,
            int? timeOffset,
            Func<IFuture<PostBan>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<PostBan> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as PostBan).PutCache(
                            cache,
                            namespaceName,
                            userId,
                            postBanName,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "postBan") {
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
                    postBanName,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<PostBan>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<PostBan> FetchAsync(
#else
        public static async Task<PostBan> FetchAsync(
#endif
            this PostBan self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string postBanName,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<PostBan>> fetchImpl
#else
            Func<Task<PostBan>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    userId,
                    postBanName,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as PostBan).PutCache(
                    cache,
                    namespaceName,
                    userId,
                    postBanName,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "postBan") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<PostBan, bool> GetCache(
            this PostBan self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string postBanName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            return cache.Get<PostBan>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    postBanName
                )
            );
        }

        public static void PutCache(
            this PostBan self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string postBanName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            var (value, find) = cache.Get<PostBan>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    postBanName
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
                    postBanName
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this PostBan self,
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
            );
            return self.CacheParentKey(
                namespaceName,
                userId,
                timeOffset
            );
        }

        public static void DeleteCache(
            this PostBan self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string postBanName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Delete<PostBan>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    postBanName
                )
            );
        }

        public static void ListSubscribe(
            this PostBan self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            Action<PostBan[]> callback
        ) {
            cache.ListSubscribe<PostBan>(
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
            this PostBan self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<PostBan>(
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