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
// ReSharper disable RedundantNameQualifier
// ReSharper disable RedundantUsingDirective
// ReSharper disable CheckNamespace
// ReSharper disable PartialTypeWithSinglePart
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedAutoPropertyAccessor.Global
// ReSharper disable UseObjectOrCollectionInitializer
// ReSharper disable ArrangeThisQualifier
// ReSharper disable NotAccessedField.Local

#pragma warning disable 1998
#pragma warning disable CS0169, CS0168

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Gs2.Core.Model;
using Gs2.Core.Net;
using Gs2.Gs2SeasonRating.Domain.Iterator;
using Gs2.Gs2SeasonRating.Model.Cache;
using Gs2.Gs2SeasonRating.Request;
using Gs2.Gs2SeasonRating.Result;
using Gs2.Gs2Auth.Model;
using Gs2.Util.LitJson;
using Gs2.Core;
using Gs2.Core.Domain;
using Gs2.Core.Exception;
using Gs2.Core.Util;
#if UNITY_2017_1_OR_NEWER
using UnityEngine;
using UnityEngine.Scripting;
#endif
#if GS2_ENABLE_UNITASK
using Cysharp.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Linq;
#else
using System.Threading;
using System.Threading.Tasks;
#endif

namespace Gs2.Gs2SeasonRating.Domain.Model
{

    public partial class UserDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2SeasonRatingRestClient _client;
        public string NamespaceName { get; } = null!;
        public string UserId { get; } = null!;
        public string NextPageToken { get; set; } = null!;

        public UserDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            string userId
        ) {
            this._gs2 = gs2;
            this._client = new Gs2SeasonRatingRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.UserId = userId;
        }

        public Gs2.Gs2SeasonRating.Domain.Model.BallotDomain Ballot(
            string seasonName,
            string sessionName,
            int? numberOfPlayer,
            string keyId
        ) {
            return new Gs2.Gs2SeasonRating.Domain.Model.BallotDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
                seasonName,
                sessionName,
                numberOfPlayer,
                keyId
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2SeasonRating.Model.Participation> Participations(
            string timeOffsetToken = null
        )
        {
            return new DescribeParticipationsByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                timeOffsetToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2SeasonRating.Model.Participation> ParticipationsAsync(
        #else
        public DescribeParticipationsByUserIdIterator ParticipationsAsync(
        #endif
            string timeOffsetToken = null
        )
        {
            return new DescribeParticipationsByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                timeOffsetToken
            );
        }

        public ulong SubscribeParticipations(
            Action<Gs2.Gs2SeasonRating.Model.Participation[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2SeasonRating.Model.Participation>(
                (null as Gs2.Gs2SeasonRating.Model.Participation).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                ),
                callback,
                () =>
                {
        #if GS2_ENABLE_UNITASK
                    async UniTask Impl() {
        #else
                    async Task Impl() {
        #endif
                        try {
        #if GS2_ENABLE_UNITASK
                            await UniTask.SwitchToMainThread();
        #endif
                            callback.Invoke(await ParticipationsAsync(
                            ).ToArrayAsync());
                        }
                        catch (System.Exception) {
                            // ignored
                        }
                    }
                    Impl().Forget();
                }
            );
        }

        #if GS2_ENABLE_UNITASK
        public async UniTask<ulong> SubscribeParticipationsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeParticipationsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2SeasonRating.Model.Participation[]> callback
        )
        {
            var items = await ParticipationsAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeParticipations(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeParticipations(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2SeasonRating.Model.Participation>(
                (null as Gs2.Gs2SeasonRating.Model.Participation).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateParticipations(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2SeasonRating.Model.Participation>(
                (null as Gs2.Gs2SeasonRating.Model.Participation).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                )
            );
        }

        public Gs2.Gs2SeasonRating.Domain.Model.ParticipationDomain Participation(
            string seasonName
        ) {
            return new Gs2.Gs2SeasonRating.Domain.Model.ParticipationDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
                seasonName
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2SeasonRating.Model.ReceivedSeasonReward> ReceivedSeasonRewards(
            string timeOffsetToken = null
        )
        {
            return new DescribeReceivedSeasonRewardsByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                timeOffsetToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2SeasonRating.Model.ReceivedSeasonReward> ReceivedSeasonRewardsAsync(
        #else
        public DescribeReceivedSeasonRewardsByUserIdIterator ReceivedSeasonRewardsAsync(
        #endif
            string timeOffsetToken = null
        )
        {
            return new DescribeReceivedSeasonRewardsByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                timeOffsetToken
            );
        }

        public ulong SubscribeReceivedSeasonRewards(
            Action<Gs2.Gs2SeasonRating.Model.ReceivedSeasonReward[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2SeasonRating.Model.ReceivedSeasonReward>(
                (null as Gs2.Gs2SeasonRating.Model.ReceivedSeasonReward).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                ),
                callback,
                () =>
                {
        #if GS2_ENABLE_UNITASK
                    async UniTask Impl() {
        #else
                    async Task Impl() {
        #endif
                        try {
        #if GS2_ENABLE_UNITASK
                            await UniTask.SwitchToMainThread();
        #endif
                            callback.Invoke(await ReceivedSeasonRewardsAsync(
                            ).ToArrayAsync());
                        }
                        catch (System.Exception) {
                            // ignored
                        }
                    }
                    Impl().Forget();
                }
            );
        }

        #if GS2_ENABLE_UNITASK
        public async UniTask<ulong> SubscribeReceivedSeasonRewardsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeReceivedSeasonRewardsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2SeasonRating.Model.ReceivedSeasonReward[]> callback
        )
        {
            var items = await ReceivedSeasonRewardsAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeReceivedSeasonRewards(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeReceivedSeasonRewards(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2SeasonRating.Model.ReceivedSeasonReward>(
                (null as Gs2.Gs2SeasonRating.Model.ReceivedSeasonReward).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateReceivedSeasonRewards(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2SeasonRating.Model.ReceivedSeasonReward>(
                (null as Gs2.Gs2SeasonRating.Model.ReceivedSeasonReward).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                )
            );
        }

        public Gs2.Gs2SeasonRating.Domain.Model.ReceivedSeasonRewardDomain ReceivedSeasonReward(
            string seasonName
        ) {
            return new Gs2.Gs2SeasonRating.Domain.Model.ReceivedSeasonRewardDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
                seasonName
            );
        }

    }

    public partial class UserDomain {

    }

    public partial class UserDomain {

    }
}
