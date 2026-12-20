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
using Gs2.Gs2GlobalCounter.Domain.Iterator;
using Gs2.Gs2GlobalCounter.Model.Cache;
using Gs2.Gs2GlobalCounter.Request;
using Gs2.Gs2GlobalCounter.Result;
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

namespace Gs2.Gs2GlobalCounter.Domain.Model
{

    public partial class UserDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2GlobalCounterRestClient _client;
        public string NamespaceName { get; } = null!;
        public string UserId { get; } = null!;
        public Gs2.Core.Model.AcquireAction[] AcquireActions { get; set; } = null!;
        public string NextPageToken { get; set; } = null!;

        public UserDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            string userId
        ) {
            this._gs2 = gs2;
            this._client = new Gs2GlobalCounterRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.UserId = userId;
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2GlobalCounter.Model.Contribution> Contributions(
            string counterName = null,
            string timeOffsetToken = null
        )
        {
            return new DescribeContributionsByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                counterName,
                timeOffsetToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2GlobalCounter.Model.Contribution> ContributionsAsync(
        #else
        public DescribeContributionsByUserIdIterator ContributionsAsync(
        #endif
            string counterName = null,
            string timeOffsetToken = null
        )
        {
            return new DescribeContributionsByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                counterName,
                timeOffsetToken
            );
        }

        public ulong SubscribeContributions(
            Action<Gs2.Gs2GlobalCounter.Model.Contribution[]> callback,
            string counterName = null
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2GlobalCounter.Model.Contribution>(
                (null as Gs2.Gs2GlobalCounter.Model.Contribution).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                ),
                items => callback.Invoke(items
                    .Where(item => counterName == null || item.CounterName == counterName)
                    .ToArray()),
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
                            callback.Invoke(await ContributionsAsync(
                                counterName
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
        public async UniTask<ulong> SubscribeContributionsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeContributionsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2GlobalCounter.Model.Contribution[]> callback,
            string counterName = null
        )
        {
            var items = await ContributionsAsync(
                counterName
            ).ToArrayAsync();
            var callbackId = SubscribeContributions(
                callback,
                counterName
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeContributions(
            ulong callbackId,
            string counterName = null
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2GlobalCounter.Model.Contribution>(
                (null as Gs2.Gs2GlobalCounter.Model.Contribution).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateContributions(
            string counterName = null
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2GlobalCounter.Model.Contribution>(
                (null as Gs2.Gs2GlobalCounter.Model.Contribution).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                )
            );
        }

        public Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain Contribution(
            string counterName,
            string targetId,
            long? season
        ) {
            return new Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
                counterName,
                targetId,
                season
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2GlobalCounter.Model.ReceivedReward> ReceivedRewards(
            string counterName = null,
            string timeOffsetToken = null
        )
        {
            return new DescribeReceivedRewardsByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                counterName,
                timeOffsetToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2GlobalCounter.Model.ReceivedReward> ReceivedRewardsAsync(
        #else
        public DescribeReceivedRewardsByUserIdIterator ReceivedRewardsAsync(
        #endif
            string counterName = null,
            string timeOffsetToken = null
        )
        {
            return new DescribeReceivedRewardsByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                counterName,
                timeOffsetToken
            );
        }

        public ulong SubscribeReceivedRewards(
            Action<Gs2.Gs2GlobalCounter.Model.ReceivedReward[]> callback,
            string counterName = null
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2GlobalCounter.Model.ReceivedReward>(
                (null as Gs2.Gs2GlobalCounter.Model.ReceivedReward).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                ),
                items => callback.Invoke(items
                    .Where(item => counterName == null || item.CounterName == counterName)
                    .ToArray()),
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
                            callback.Invoke(await ReceivedRewardsAsync(
                                counterName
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
        public async UniTask<ulong> SubscribeReceivedRewardsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeReceivedRewardsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2GlobalCounter.Model.ReceivedReward[]> callback,
            string counterName = null
        )
        {
            var items = await ReceivedRewardsAsync(
                counterName
            ).ToArrayAsync();
            var callbackId = SubscribeReceivedRewards(
                callback,
                counterName
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeReceivedRewards(
            ulong callbackId,
            string counterName = null
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2GlobalCounter.Model.ReceivedReward>(
                (null as Gs2.Gs2GlobalCounter.Model.ReceivedReward).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateReceivedRewards(
            string counterName = null
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2GlobalCounter.Model.ReceivedReward>(
                (null as Gs2.Gs2GlobalCounter.Model.ReceivedReward).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                )
            );
        }

        public Gs2.Gs2GlobalCounter.Domain.Model.ReceivedRewardDomain ReceivedReward(
            string counterName,
            string targetId,
            long? season
        ) {
            return new Gs2.Gs2GlobalCounter.Domain.Model.ReceivedRewardDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
                counterName,
                targetId,
                season
            );
        }

    }

    public partial class UserDomain {

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain> IncreaseFuture(
            IncreaseByUserIdRequest request
        ) => IncreaseAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain> IncreaseAsync(
        #else
        public async Task<Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain> IncreaseAsync(
        #endif
            IncreaseByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.IncreaseByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.UserId,
                result?.Item?.CounterName,
                result?.Item?.TargetId,
                result?.Item?.Season
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain> CountUpFuture(
            CountUpByUserIdRequest request
        ) => CountUpAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain> CountUpAsync(
        #else
        public async Task<Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain> CountUpAsync(
        #endif
            CountUpByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.CountUpByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.UserId,
                result?.Item?.CounterName,
                result?.Item?.TargetId,
                result?.Item?.Season
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain> DecreaseFuture(
            DecreaseByUserIdRequest request
        ) => DecreaseAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain> DecreaseAsync(
        #else
        public async Task<Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain> DecreaseAsync(
        #endif
            DecreaseByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.DecreaseByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.UserId,
                result?.Item?.CounterName,
                result?.Item?.TargetId,
                result?.Item?.Season
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain> VerifyContributionFuture(
            VerifyContributionByUserIdRequest request
        ) => VerifyContributionAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain> VerifyContributionAsync(
        #else
        public async Task<Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain> VerifyContributionAsync(
        #endif
            VerifyContributionByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.VerifyContributionByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2GlobalCounter.Domain.Model.ContributionDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.UserId,
                result?.Item?.CounterName,
                result?.Item?.TargetId,
                result?.Item?.Season
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Core.Domain.TransactionDomain> ReceiveRewardFuture(
            ReceiveRewardByUserIdRequest request
        ) => ReceiveRewardAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Core.Domain.TransactionDomain> ReceiveRewardAsync(
        #else
        public async Task<Gs2.Core.Domain.TransactionDomain> ReceiveRewardAsync(
        #endif
            ReceiveRewardByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.ReceiveRewardByUserIdAsync(request)
            );
            var transaction = Gs2.Core.Domain.TransactionDomainFactory.ToTransaction(
                this._gs2,
                this.UserId,
                result.AutoRunStampSheet ?? false,
                result.TransactionId,
                result.StampSheet,
                result.StampSheetEncryptionKeyId,
                result.AtomicCommit,
                result.TransactionResult,
                result.Metadata
            );
            if (result.StampSheet != null) {
                await transaction.WaitAsync(true);
            }
            return transaction;
        }

    }

    public partial class UserDomain {

    }
}
