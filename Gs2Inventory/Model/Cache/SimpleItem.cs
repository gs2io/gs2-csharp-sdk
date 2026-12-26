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

namespace Gs2.Gs2Inventory.Model.Cache
{
    public static partial class SimpleItemExt
    {
        public static string CacheParentKey(
            this SimpleItem self,
            string namespaceName,
            string userId,
            string inventoryName,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "inventory",
                namespaceName,
                userId,
                inventoryName,
                timeOffset?.ToString() ?? "0",
                "SimpleItem"
            );
        }

        public static string CacheKey(
            this SimpleItem self,
            string itemName
        ) {
            return string.Join(
                ":",
                itemName
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<SimpleItem> FetchFuture(
            this SimpleItem self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string inventoryName,
            string itemName,
            int? timeOffset,
            Func<IFuture<SimpleItem>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<SimpleItem> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as SimpleItem).PutCache(
                            cache,
                            namespaceName,
                            userId,
                            inventoryName,
                            itemName,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "simpleItem") {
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
                    inventoryName,
                    itemName,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<SimpleItem>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<SimpleItem> FetchAsync(
#else
        public static async Task<SimpleItem> FetchAsync(
#endif
            this SimpleItem self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string inventoryName,
            string itemName,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<SimpleItem>> fetchImpl
#else
            Func<Task<SimpleItem>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    userId,
                    inventoryName,
                    itemName,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as SimpleItem).PutCache(
                    cache,
                    namespaceName,
                    userId,
                    inventoryName,
                    itemName,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "simpleItem") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<SimpleItem, bool> GetCache(
            this SimpleItem self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string inventoryName,
            string itemName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            return cache.Get<SimpleItem>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    inventoryName,
                    timeOffset
                ),
                self.CacheKey(
                    itemName
                )
            );
        }

        public static void PutCache(
            this SimpleItem self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string inventoryName,
            string itemName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            var (value, find) = cache.Get<SimpleItem>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    inventoryName,
                    timeOffset
                ),
                self.CacheKey(
                    itemName
                )
            );
/* diff --- start
            if (find && (value?.Revision ?? -1) > (self?.Revision ?? -1) && (self?.Revision ?? -1) > 1) {
 diff --- end */
            if (find && (value?.Revision ?? 0) > (self?.Revision ?? 0) && (self?.Revision ?? 0) > 1) { /* diff +++ */
                return;
/* diff --- start
            }
            if (find && (value?.Revision ?? -1) == (self?.Revision ?? -1)) {
                return;
            }
            if (self?.Count == 0) {
                self = null;
 diff --- end */
            }
            cache.Put(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    inventoryName,
                    timeOffset
                ),
                self.CacheKey(
                    itemName
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this SimpleItem self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            self.PutCache(
                cache,
                namespaceName,
                userId,
                SimpleItem.GetInventoryNameFromGrn(self.ItemId),
                self.ItemName,
                timeOffset
            );
            return self.CacheParentKey(
                namespaceName,
                userId,
                SimpleItem.GetInventoryNameFromGrn(self.ItemId),
                timeOffset
            );
        }

/* diff +++ start */
        // 一覧に無いと分かっていれば、GetSimpleItem と同じ 0 個の値をキャッシュに入れて返す。分からなければ null
        internal static SimpleItem PutKnownZero(
            this SimpleItem self,
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            string userId,
            string inventoryName,
            string itemName,
            int? timeOffset
        ) {
            if (userId == null || string.IsNullOrEmpty(itemName) || string.IsNullOrEmpty(gs2.RestSession?.OwnerId)) {
                return null;
            }
            var item = Gs2.Gs2Inventory.Domain.SpeculativeExecutor.SimpleItemSpeculativeState.KnownZero(
                $"grn:gs2:{gs2.RestSession.Region.DisplayName()}:{gs2.RestSession.OwnerId}:inventory:{namespaceName}:" +
                $"user:{userId}:simple:inventory:{inventoryName}:item:{itemName}",
                userId,
                itemName
            );
            return gs2.Cache.PutIfKnownAbsent(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    inventoryName,
                    timeOffset
                ),
                self.CacheKey(
                    itemName
                ),
                item
            ) ? item : null;
        }
/* diff +++ end */

        public static void DeleteCache(
            this SimpleItem self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string inventoryName,
            string itemName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Delete<SimpleItem>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    inventoryName,
                    timeOffset
                ),
                self.CacheKey(
                    itemName
                )
            );
        }

        public static void ListSubscribe(
            this SimpleItem self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string inventoryName,
            int? timeOffset,
            Action<SimpleItem[]> callback
        ) {
            cache.ListSubscribe<SimpleItem>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    inventoryName,
                    timeOffset
                ),
                callback,
                () => {}
            );
        }

        public static void ListUnsubscribe(
            this SimpleItem self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string inventoryName,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<SimpleItem>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    inventoryName,
                    timeOffset
                ),
                callbackId
            );
        }
    }
}