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

namespace Gs2.Gs2SerialKey.Model.Cache
{
    public static partial class SerialKeyExt
    {
        public static string CacheParentKey(
            this SerialKey self,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "serialKey",
                namespaceName,
/* diff --- start
                userId,
                timeOffset?.ToString() ?? "0",
 diff --- end */
                "Singleton", /* diff +++ */
                "SerialKey"
            );
        }

        public static string CacheKey(
            this SerialKey self,
            string serialKeyCode
        ) {
            return string.Join(
                ":",
                serialKeyCode
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<SerialKey> FetchFuture(
            this SerialKey self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string serialKeyCode,
            int? timeOffset,
            Func<IFuture<SerialKey>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<SerialKey> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as SerialKey).PutCache(
                            cache,
                            namespaceName,
                            userId,
                            serialKeyCode,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "serialKey") {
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
                    serialKeyCode,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<SerialKey>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<SerialKey> FetchAsync(
#else
        public static async Task<SerialKey> FetchAsync(
#endif
            this SerialKey self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string serialKeyCode,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<SerialKey>> fetchImpl
#else
            Func<Task<SerialKey>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    userId,
                    serialKeyCode,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as SerialKey).PutCache(
                    cache,
                    namespaceName,
                    userId,
                    serialKeyCode,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "serialKey") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<SerialKey, bool> GetCache(
            this SerialKey self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string serialKeyCode,
            int? timeOffset
        ) {
/* diff --- start
            if (userId == null) {
                throw new NullReferenceException();
            }
 diff --- end */
            return cache.Get<SerialKey>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    serialKeyCode
                )
            );
        }

        public static void PutCache(
            this SerialKey self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string serialKeyCode,
            int? timeOffset
        ) {
/* diff --- start
            if (userId == null) {
                throw new NullReferenceException();
            }
 diff --- end */
            var (value, find) = cache.Get<SerialKey>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    serialKeyCode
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
                    serialKeyCode
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static void DeleteCache(
            this SerialKey self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string serialKeyCode,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Delete<SerialKey>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    serialKeyCode
                )
            );
        }

        public static void ListSubscribe(
            this SerialKey self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            Action<SerialKey[]> callback
        ) {
            cache.ListSubscribe<SerialKey>(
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
            this SerialKey self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<SerialKey>(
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