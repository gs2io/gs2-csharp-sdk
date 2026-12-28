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

namespace Gs2.Gs2Mission.Model.Cache
{
    public static partial class CompleteExt
    {
        public static string CacheParentKey(
            this Complete self,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            return string.Join(
                ":",
                "mission",
                namespaceName,
                userId,
                timeOffset?.ToString() ?? "0",
                "Complete"
            );
        }

        public static string CacheKey(
            this Complete self,
            string missionGroupName
        ) {
            return string.Join(
                ":",
                missionGroupName
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<Complete> FetchFuture(
            this Complete self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string missionGroupName,
            int? timeOffset,
            Func<IFuture<Complete>> fetchImpl
        ) {
            IEnumerator Impl(IFuture<Complete> self)
            {
                var future = fetchImpl();
                yield return future;
                if (future.Error != null)
                {
                    if (future.Error is Gs2.Core.Exception.NotFoundException e)
                    {
                        (null as Complete).PutCache(
                            cache,
                            namespaceName,
                            userId,
                            missionGroupName,
                            timeOffset
                        );
                        if (e.Errors.Length != 0 && e.Errors[0].Component == "complete") {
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
                    missionGroupName,
                    timeOffset
                );
                self.OnComplete(item);
            }
            return new Gs2InlineFuture<Complete>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<Complete> FetchAsync(
#else
        public static async Task<Complete> FetchAsync(
#endif
            this Complete self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string missionGroupName,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<Complete>> fetchImpl
#else
            Func<Task<Complete>> fetchImpl
#endif
        ) {
            try {
                var item = await fetchImpl();
                item.PutCache(
                    cache,
                    namespaceName,
                    userId,
                    missionGroupName,
                    timeOffset
                );
                return item;
            }
            catch (Gs2.Core.Exception.NotFoundException e) {
                (null as Complete).PutCache(
                    cache,
                    namespaceName,
                    userId,
                    missionGroupName,
                    timeOffset
                );
                if (e.errors.Length == 0 || e.errors[0].component != "complete") {
                    throw;
                }
                return null;
            }
        }

        public static Tuple<Complete, bool> GetCache(
            this Complete self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string missionGroupName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            return cache.Get<Complete>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    missionGroupName
                )
            );
        }

        public static void PutCache(
            this Complete self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string missionGroupName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            var (value, find) = cache.Get<Complete>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    missionGroupName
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
/* diff --- start
            if (find && (value?.Revision ?? -1) == (self?.Revision ?? -1)) {
 diff --- end */
/* diff +++ start */
            if (find &&
                (value?.Revision ?? -1) == (self?.Revision ?? -1) &&
                (self?.Revision ?? -1) != 0) {
/* diff +++ end */
                return;
            }
            cache.Put(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    missionGroupName
                ),
                self,
                UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.Core.Domain.Gs2.DefaultCacheMinutes
            );
        }

        public static string PutUserData(
            this Complete self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset
        ) {
            self.PutCache(
                cache,
                namespaceName,
                userId,
                self.MissionGroupName,
                timeOffset
            );
            return self.CacheParentKey(
                namespaceName,
                userId,
                timeOffset
            );
        }

/* diff +++ start */
        // 一覧に無いと分かっていて、ミッショングループモデルもキャッシュにあれば、GetComplete と同じ未達成の値をキャッシュに入れて返す。分からなければ null
        internal static Complete PutKnownZero(
            this Complete self,
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            string userId,
            string missionGroupName,
            int? timeOffset
        ) {
            if (userId == null || string.IsNullOrEmpty(missionGroupName) || string.IsNullOrEmpty(gs2.RestSession?.OwnerId)) {
                return null;
            }
            var model = (null as MissionGroupModel).GetCache(gs2.Cache, namespaceName, missionGroupName, null).Item1;
            if (model == null) {
                return null;
            }
            var nextResetAt = ResetTiming.Next(ResetTiming.Now(timeOffset), model.ResetType, model.ResetDayOfMonth, model.ResetDayOfWeek, model.ResetHour, model.AnchorTimestamp, model.Days);
            if (nextResetAt == null) {
                return null;
            }
            var item = new Complete()
                .WithCompleteId($"grn:gs2:{gs2.RestSession.Region.DisplayName()}:{gs2.RestSession.OwnerId}:mission:{namespaceName}:user:{userId}:group:{missionGroupName}:complete")
                .WithUserId(userId)
                .WithMissionGroupName(missionGroupName)
                .WithCompletedMissionTaskNames(Array.Empty<string>())
                .WithReceivedMissionTaskNames(Array.Empty<string>())
                .WithNextResetAt(nextResetAt)
                .WithRevision(0);
            return gs2.Cache.PutIfKnownAbsent(
                self.CacheParentKey(namespaceName, userId, timeOffset),
                self.CacheKey(missionGroupName),
                item
            ) ? item : null;
        }
/* diff +++ end */

        public static void DeleteCache(
            this Complete self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            string missionGroupName,
            int? timeOffset
        ) {
            if (userId == null) {
                throw new NullReferenceException();
            }
            cache.Delete<Complete>(
                self.CacheParentKey(
                    namespaceName,
                    userId,
                    timeOffset
                ),
                self.CacheKey(
                    missionGroupName
                )
            );
        }

        public static void ListSubscribe(
            this Complete self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            Action<Complete[]> callback
        ) {
            cache.ListSubscribe<Complete>(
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
            this Complete self,
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            ulong callbackId
        ) {
            cache.ListUnsubscribe<Complete>(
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