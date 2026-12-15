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
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Gs2.Core.Model;
using Gs2.Core.Net;
using Gs2.Gs2Ranking.Domain.Iterator;
using Gs2.Gs2Ranking.Model.Cache;
using Gs2.Gs2Ranking.Request;
using Gs2.Gs2Ranking.Result;
using Gs2.Gs2Auth.Model;
using Gs2.Util.LitJson;
using Gs2.Core;
using Gs2.Core.Domain;
using Gs2.Core.Exception;
using Gs2.Core.Util;
#if UNITY_2017_1_OR_NEWER
using UnityEngine;
using UnityEngine.Scripting;
using System.Collections;
#endif
#if GS2_ENABLE_UNITASK
using Cysharp.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Linq;
#else
using System.Threading;
using System.Threading.Tasks;
#endif

namespace Gs2.Gs2Ranking.Domain.Model
{

    public partial class RankingCategoryAccessTokenDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2RankingRestClient _client;
        public string NamespaceName { get; } = null!;
        public AccessToken AccessToken { get; }
        public string UserId => this.AccessToken.UserId;
        public string CategoryName { get; } = null!;
        public string AdditionalScopeName { get; } = null!;
        public string NextPageToken { get; set; } = null!;
        public bool? Processing { get; set; } = null!;

        public RankingCategoryAccessTokenDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            AccessToken accessToken,
            string categoryName,
            string additionalScopeName
        ) {
            this._gs2 = gs2;
            this._client = new Gs2RankingRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.AccessToken = accessToken;
            this.CategoryName = categoryName;
            this.AdditionalScopeName = additionalScopeName;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Ranking.Domain.Model.SubscribeUserAccessTokenDomain> SubscribeFuture(
            SubscribeRequest request
        ) => SubscribeAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Ranking.Domain.Model.SubscribeUserAccessTokenDomain> SubscribeAsync(
        #else
        public async Task<Gs2.Gs2Ranking.Domain.Model.SubscribeUserAccessTokenDomain> SubscribeAsync(
        #endif
            SubscribeRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithCategoryName(this.CategoryName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.SubscribeAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = new Gs2.Gs2Ranking.Domain.Model.SubscribeUserAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                result?.Item?.CategoryName,
                this.AdditionalScopeName,
                result?.Item?.TargetUserId
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Ranking.Domain.Model.ScoreAccessTokenDomain> PutScoreFuture(
            PutScoreRequest request
        ) => PutScoreAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Ranking.Domain.Model.ScoreAccessTokenDomain> PutScoreAsync(
        #else
        public async Task<Gs2.Gs2Ranking.Domain.Model.ScoreAccessTokenDomain> PutScoreAsync(
        #endif
            PutScoreRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithCategoryName(this.CategoryName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.PutScoreAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = new Gs2.Gs2Ranking.Domain.Model.ScoreAccessTokenDomain(
                this._gs2,
                request.NamespaceName,
                this.AccessToken,
                result?.Item?.CategoryName,
                result?.Item?.ScorerUserId,
                result?.Item?.UniqueId
            );

            return domain;
        }

        public Gs2.Gs2Ranking.Domain.Model.SubscribeAccessTokenDomain Subscribe(
        ) {
            return new Gs2.Gs2Ranking.Domain.Model.SubscribeAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                this.CategoryName,
                this.AdditionalScopeName
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Ranking.Model.SubscribeUser> SubscribeUsers(
        )
        {
            return new DescribeSubscribesByCategoryNameIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.CategoryName,
                this.AccessToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Ranking.Model.SubscribeUser> SubscribeUsersAsync(
        #else
        public DescribeSubscribesByCategoryNameIterator SubscribeUsersAsync(
        #endif
        )
        {
            return new DescribeSubscribesByCategoryNameIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.CategoryName,
                this.AccessToken
            );
        }

        public ulong SubscribeSubscribeUsers(
            Action<Gs2.Gs2Ranking.Model.SubscribeUser[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Ranking.Model.SubscribeUser>(
                (null as Gs2.Gs2Ranking.Model.SubscribeUser).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.CategoryName,
                    this.AdditionalScopeName,
                    this.AccessToken?.TimeOffset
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
/* diff --- start
                            callback.Invoke(await SubscribeUsersAsync(
                            ).ToArrayAsync());
 diff --- end */
                            callback.Invoke(await SubscribeUsersAsync().ToArrayAsync()); /* diff +++ */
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
        public async UniTask<ulong> SubscribeSubscribeUsersWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeSubscribeUsersWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Ranking.Model.SubscribeUser[]> callback
        )
        {
            var items = await SubscribeUsersAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeSubscribeUsers(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeSubscribeUsers(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Ranking.Model.SubscribeUser>(
                (null as Gs2.Gs2Ranking.Model.SubscribeUser).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.CategoryName,
                    this.AdditionalScopeName,
                    this.AccessToken?.TimeOffset
                ),
                callbackId
            );
        }

        public void InvalidateSubscribeUsers(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Ranking.Model.SubscribeUser>(
                (null as Gs2.Gs2Ranking.Model.SubscribeUser).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.CategoryName,
                    this.AdditionalScopeName,
                    this.AccessToken?.TimeOffset
                )
            );
        }

        public Gs2.Gs2Ranking.Domain.Model.SubscribeUserAccessTokenDomain SubscribeUser(
            string targetUserId
        ) {
            return new Gs2.Gs2Ranking.Domain.Model.SubscribeUserAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                this.CategoryName,
                this.AdditionalScopeName,
                targetUserId
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Ranking.Model.Ranking> Rankings(
        )
        {
            return new DescribeRankingsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.CategoryName,
                this.AccessToken,
                this.AdditionalScopeName
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Ranking.Model.Ranking> RankingsAsync(
        #else
        public DescribeRankingsIterator RankingsAsync(
        #endif
        )
        {
            return new DescribeRankingsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.CategoryName,
                this.AccessToken,
                this.AdditionalScopeName
            );
        }

        public ulong SubscribeRankings(
            Action<Gs2.Gs2Ranking.Model.Ranking[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Ranking.Model.Ranking>(
                (null as Gs2.Gs2Ranking.Model.Ranking).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.CategoryName,
                    this.AdditionalScopeName,
                    this.AccessToken?.TimeOffset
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
/* diff --- start
                            callback.Invoke(await RankingsAsync(
                            ).ToArrayAsync());
 diff --- end */
                            callback.Invoke(await RankingsAsync().ToArrayAsync()); /* diff +++ */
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
        public async UniTask<ulong> SubscribeRankingsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeRankingsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Ranking.Model.Ranking[]> callback
        )
        {
            var items = await RankingsAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeRankings(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeRankings(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Ranking.Model.Ranking>(
                (null as Gs2.Gs2Ranking.Model.Ranking).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.CategoryName,
                    this.AdditionalScopeName,
                    this.AccessToken?.TimeOffset
                ),
                callbackId
            );
        }

        public void InvalidateRankings(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Ranking.Model.Ranking>(
                (null as Gs2.Gs2Ranking.Model.Ranking).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.CategoryName,
                    this.AdditionalScopeName,
                    this.AccessToken?.TimeOffset
                )
            );
        }

        public Gs2.Gs2Ranking.Domain.Model.RankingAccessTokenDomain Ranking(
            string scorerUserId = null,
            long? index = null
        ) {
            return new Gs2.Gs2Ranking.Domain.Model.RankingAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                this.CategoryName,
                this.AdditionalScopeName,
                scorerUserId,
                index
            );
        }

    }
}
