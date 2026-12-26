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

namespace Gs2.Gs2Version.Model.Cache
{
    public static partial class MaintenanceModelMasterExt
    {
        public static string CacheParentKey(
            this MaintenanceModelMaster self,
            string namespaceName,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "version",
                namespaceName,
                timeOffset?.ToString() ?? "0",
                "MaintenanceModelMaster"
            );
        }

        public static string CacheKey(
            this MaintenanceModelMaster self,
            string maintenanceName
        ) {
            return string.Join(
                ":",
                maintenanceName
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<MaintenanceModelMaster> FetchFuture(
            this MaintenanceModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string maintenanceName,
            int? timeOffset,
            Func<IFuture<MaintenanceModelMaster>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<MaintenanceModelMaster> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as MaintenanceModelMaster).PutCache(
                            cache,
                            namespaceName,
                            maintenanceName,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "maintenanceModelMaster") {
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
                    maintenanceName,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<MaintenanceModelMaster>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<MaintenanceModelMaster> FetchAsync(
#else
        public static async Task<MaintenanceModelMaster> FetchAsync(
#endif
            this MaintenanceModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string maintenanceName,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<MaintenanceModelMaster>> fetchImpl
#else
            Func<Task<MaintenanceModelMaster>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    maintenanceName,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as MaintenanceModelMaster).PutCache(
                    cache,
                    namespaceName,
                    maintenanceName,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "maintenanceModelMaster") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<MaintenanceModelMaster, bool> GetCache(
            this MaintenanceModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string maintenanceName,
            int? timeOffset
        ) {
            return cache.Get<MaintenanceModelMaster>(
                self.CacheParentKey(
                    namespaceName,
                    timeOffset
                ),
                self.CacheKey(
                    maintenanceName
                )
            );
        }

        public static void PutCache(
            this MaintenanceModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string maintenanceName,
            int? timeOffset
        ) {
            var (value, find) = cache.Get<MaintenanceModelMaster>(
                self.CacheParentKey(
                    namespaceName,
                    timeOffset
                ),
                self.CacheKey(
                    maintenanceName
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
                    timeOffset
                ),
                self.CacheKey(
                    maintenanceName
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this MaintenanceModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            self.PutCache(
                cache,
                namespaceName,
                self.Name,
                timeOffset
            );
            return self.CacheParentKey(
                namespaceName,
                timeOffset
            );
        }

        public static void DeleteCache(
            this MaintenanceModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            string maintenanceName,
            int? timeOffset
        ) {
            cache.Delete<MaintenanceModelMaster>(
                self.CacheParentKey(
                    namespaceName,
                    timeOffset
                ),
                self.CacheKey(
                    maintenanceName
                )
            );
        }

        public static void ListSubscribe(
            this MaintenanceModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            int? timeOffset,
            Action<MaintenanceModelMaster[]> callback
        ) {
            cache.ListSubscribe<MaintenanceModelMaster>(
                self.CacheParentKey(
                    namespaceName,
                    timeOffset
                ),
                callback,
                () => {}
            );
        }

        public static void ListUnsubscribe(
            this MaintenanceModelMaster self,
            CacheDatabase cache,
            string namespaceName,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<MaintenanceModelMaster>(
                self.CacheParentKey(
                    namespaceName,
                    timeOffset
                ),
                callbackId
            );
        }
    }
}