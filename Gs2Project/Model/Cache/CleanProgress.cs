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

namespace Gs2.Gs2Project.Model.Cache
{
    public static partial class CleanProgressExt
    {
        public static string CacheParentKey(
            this CleanProgress self,
            string accountName,
            string projectName,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "project",
                accountName,
                projectName,
                timeOffset?.ToString() ?? "0",
                "CleanProgress"
            );
        }

        public static string CacheKey(
            this CleanProgress self,
            string transactionId
        ) {
            return string.Join(
                ":",
                transactionId
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<CleanProgress> FetchFuture(
            this CleanProgress self,
            CacheDatabase cache,
            string accountName,
            string projectName,
            string transactionId,
            int? timeOffset,
            Func<IFuture<CleanProgress>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<CleanProgress> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as CleanProgress).PutCache(
                            cache,
                            accountName,
                            projectName,
                            transactionId,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "cleanProgress") {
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
                    accountName,
                    projectName,
                    transactionId,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<CleanProgress>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<CleanProgress> FetchAsync(
#else
        public static async Task<CleanProgress> FetchAsync(
#endif
            this CleanProgress self,
            CacheDatabase cache,
            string accountName,
            string projectName,
            string transactionId,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<CleanProgress>> fetchImpl
#else
            Func<Task<CleanProgress>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    accountName,
                    projectName,
                    transactionId,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as CleanProgress).PutCache(
                    cache,
                    accountName,
                    projectName,
                    transactionId,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "cleanProgress") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<CleanProgress, bool> GetCache(
            this CleanProgress self,
            CacheDatabase cache,
            string accountName,
            string projectName,
            string transactionId,
            int? timeOffset
        ) {
            return cache.Get<CleanProgress>(
                self.CacheParentKey(
                    accountName,
                    projectName,
                    timeOffset
                ),
                self.CacheKey(
                    transactionId
                )
            );
        }

        public static void PutCache(
            this CleanProgress self,
            CacheDatabase cache,
            string accountName,
            string projectName,
            string transactionId,
            int? timeOffset
        ) {
            var (value, find) = cache.Get<CleanProgress>(
                self.CacheParentKey(
                    accountName,
                    projectName,
                    timeOffset
                ),
                self.CacheKey(
                    transactionId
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
                    accountName,
                    projectName,
                    timeOffset
                ),
                self.CacheKey(
                    transactionId
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this CleanProgress self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            self.PutCache(
                cache,
                CleanProgress.GetAccountNameFromGrn(self.CleanProgressId),
                CleanProgress.GetProjectNameFromGrn(self.CleanProgressId),
                self.TransactionId,
                timeOffset
            );
            return self.CacheParentKey(
                CleanProgress.GetAccountNameFromGrn(self.CleanProgressId),
                CleanProgress.GetProjectNameFromGrn(self.CleanProgressId),
                timeOffset
            );
        }

        public static void DeleteCache(
            this CleanProgress self,
            CacheDatabase cache,
            string accountName,
            string projectName,
            string transactionId,
            int? timeOffset
        ) {
            cache.Delete<CleanProgress>(
                self.CacheParentKey(
                    accountName,
                    projectName,
                    timeOffset
                ),
                self.CacheKey(
                    transactionId
                )
            );
        }

        public static void ListSubscribe(
            this CleanProgress self,
            CacheDatabase cache,
            string accountName,
            string projectName,
            int? timeOffset,
            Action<CleanProgress[]> callback
        ) {
            cache.ListSubscribe<CleanProgress>(
                self.CacheParentKey(
                    accountName,
                    projectName,
                    timeOffset
                ),
                callback,
                () => {}
            );
        }

        public static void ListUnsubscribe(
            this CleanProgress self,
            CacheDatabase cache,
            string accountName,
            string projectName,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<CleanProgress>(
                self.CacheParentKey(
                    accountName,
                    projectName,
                    timeOffset
                ),
                callbackId
            );
        }
    }
}