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

namespace Gs2.Gs2Formation.Model.Cache
{
    public static partial class PropertyFormExt
    {
        public static string CacheParentKey(
            this PropertyForm self,
            string namespaceName,
            string userId,
            string propertyFormModelName,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "formation",
                namespaceName,
                userId,
                propertyFormModelName,
                timeOffset?.ToString() ?? "0",
                "PropertyForm"
            );
        }

        public static string CacheKey(
            this PropertyForm self,
            string propertyId
        ) {
            return string.Join(
                ":",
                propertyId
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<PropertyForm> FetchFuture(
            this PropertyForm self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string propertyFormModelName,
            string propertyId,
            int? timeOffset,
            Func<IFuture<PropertyForm>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<PropertyForm> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as PropertyForm).PutCache(
                            cache,
                            namespaceName,
                            userId,
                            propertyFormModelName,
                            propertyId,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "propertyForm") {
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
                    propertyFormModelName,
                    propertyId,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<PropertyForm>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<PropertyForm> FetchAsync(
#else
        public static async Task<PropertyForm> FetchAsync(
#endif
            this PropertyForm self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string propertyFormModelName,
            string propertyId,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<PropertyForm>> fetchImpl
#else
            Func<Task<PropertyForm>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    userId,
                    propertyFormModelName,
                    propertyId,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as PropertyForm).PutCache(
                    cache,
                    namespaceName,
                    userId,
                    propertyFormModelName,
                    propertyId,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "propertyForm") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<PropertyForm, bool> GetCache(
            this PropertyForm self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string propertyFormModelName,
            string propertyId,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            return cache.Get<PropertyForm>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    propertyFormModelName,
                    timeOffset
                ),
                self.CacheKey(
                    propertyId
                )
            );
        }

        public static void PutCache(
            this PropertyForm self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string propertyFormModelName,
            string propertyId,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            var (value, find) = cache.Get<PropertyForm>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    propertyFormModelName,
                    timeOffset
                ),
                self.CacheKey(
                    propertyId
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
                    propertyFormModelName,
                    timeOffset
                ),
                self.CacheKey(
                    propertyId
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this PropertyForm self,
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
                self.PropertyId,
                timeOffset
            );
            return self.CacheParentKey(
                namespaceName,
                userId,
                self.Name,
                timeOffset
            );
        }

        public static void DeleteCache(
            this PropertyForm self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string propertyFormModelName,
            string propertyId,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Delete<PropertyForm>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    propertyFormModelName,
                    timeOffset
                ),
                self.CacheKey(
                    propertyId
                )
            );
        }

        public static void ListSubscribe(
            this PropertyForm self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string propertyFormModelName,
            int? timeOffset,
            Action<PropertyForm[]> callback
        ) {
            cache.ListSubscribe<PropertyForm>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    propertyFormModelName,
                    timeOffset
                ),
                callback,
                () => {}
            );
        }

        public static void ListUnsubscribe(
            this PropertyForm self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string propertyFormModelName,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<PropertyForm>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    propertyFormModelName,
                    timeOffset
                ),
                callbackId
            );
        }
    }
}