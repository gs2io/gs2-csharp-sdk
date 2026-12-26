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

namespace Gs2.Gs2MegaField.Model.Cache
{
    public static partial class LayerModelMasterExt
    {
        public static string CacheParentKey(
            this LayerModelMaster self,
            string namespaceName,
            string areaModelName,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "megaField",
                namespaceName,
                areaModelName,
                timeOffset?.ToString() ?? "0",
                "LayerModelMaster"
            );
        }

        public static string CacheKey(
            this LayerModelMaster self,
            string layerModelName
        ) {
            return string.Join(
                ":",
                layerModelName
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<LayerModelMaster> FetchFuture(
            this LayerModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string areaModelName,
            string layerModelName,
            int? timeOffset,
            Func<IFuture<LayerModelMaster>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<LayerModelMaster> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as LayerModelMaster).PutCache(
                            cache,
                            namespaceName,
                            areaModelName,
                            layerModelName,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "layerModelMaster") {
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
                    areaModelName,
                    layerModelName,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<LayerModelMaster>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<LayerModelMaster> FetchAsync(
#else
        public static async Task<LayerModelMaster> FetchAsync(
#endif
            this LayerModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string areaModelName,
            string layerModelName,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<LayerModelMaster>> fetchImpl
#else
            Func<Task<LayerModelMaster>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    areaModelName,
                    layerModelName,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as LayerModelMaster).PutCache(
                    cache,
                    namespaceName,
                    areaModelName,
                    layerModelName,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "layerModelMaster") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<LayerModelMaster, bool> GetCache(
            this LayerModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string areaModelName,
            string layerModelName,
            int? timeOffset
        ) {
            return cache.Get<LayerModelMaster>(
                self.CacheParentKey(
                    namespaceName,
                    areaModelName,
                    timeOffset
                ),
                self.CacheKey(
                    layerModelName
                )
            );
        }

        public static void PutCache(
            this LayerModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string areaModelName,
            string layerModelName,
            int? timeOffset
        ) {
            var (value, find) = cache.Get<LayerModelMaster>(
                self.CacheParentKey(
                    namespaceName,
                    areaModelName,
                    timeOffset
                ),
                self.CacheKey(
                    layerModelName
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
                    areaModelName,
                    timeOffset
                ),
                self.CacheKey(
                    layerModelName
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this LayerModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            self.PutCache(
                cache,
                namespaceName,
                LayerModelMaster.GetAreaModelNameFromGrn(self.LayerModelMasterId),
                self.Name,
                timeOffset
            );
            return self.CacheParentKey(
                namespaceName,
                LayerModelMaster.GetAreaModelNameFromGrn(self.LayerModelMasterId),
                timeOffset
            );
        }

        public static void DeleteCache(
            this LayerModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string areaModelName,
            string layerModelName,
            int? timeOffset
        ) {
            cache.Delete<LayerModelMaster>(
                self.CacheParentKey(
                    namespaceName,
                    areaModelName,
                    timeOffset
                ),
                self.CacheKey(
                    layerModelName
                )
            );
        }

        public static void ListSubscribe(
            this LayerModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string areaModelName,
            int? timeOffset,
            Action<LayerModelMaster[]> callback
        ) {
            cache.ListSubscribe<LayerModelMaster>(
                self.CacheParentKey(
                    namespaceName,
                    areaModelName,
                    timeOffset
                ),
                callback,
                () => {}
            );
        }

        public static void ListUnsubscribe(
            this LayerModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string areaModelName,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<LayerModelMaster>(
                self.CacheParentKey(
                    namespaceName,
                    areaModelName,
                    timeOffset
                ),
                callbackId
            );
        }
    }
}