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
using Gs2.Gs2Ranking2.Domain.Iterator;
using Gs2.Gs2Ranking2.Model.Cache;
using Gs2.Gs2Ranking2.Request;
using Gs2.Gs2Ranking2.Result;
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

namespace Gs2.Gs2Ranking2.Domain.Model
{

    public partial class NamespaceDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2Ranking2RestClient _client;
        public string NamespaceName { get; } = null!;
        public string Status { get; set; } = null!;
        public string Url { get; set; } = null!;
        public string UploadToken { get; set; } = null!;
        public string UploadUrl { get; set; } = null!;
        public string NextPageToken { get; set; } = null!;

        public NamespaceDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName
        ) {
            this._gs2 = gs2;
            this._client = new Gs2Ranking2RestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
        }

        public Gs2.Gs2Ranking2.Domain.Model.CurrentRankingMasterDomain CurrentRankingMaster(
        ) {
            return new Gs2.Gs2Ranking2.Domain.Model.CurrentRankingMasterDomain(
                this._gs2,
                this.NamespaceName
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Ranking2.Model.GlobalRankingModel> GlobalRankingModels(
        )
        {
            return new DescribeGlobalRankingModelsIterator(
                this._gs2,
                this._client,
                this.NamespaceName
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Ranking2.Model.GlobalRankingModel> GlobalRankingModelsAsync(
        #else
        public DescribeGlobalRankingModelsIterator GlobalRankingModelsAsync(
        #endif
        )
        {
            return new DescribeGlobalRankingModelsIterator(
                this._gs2,
                this._client,
                this.NamespaceName
            );
        }

        public ulong SubscribeGlobalRankingModels(
            Action<Gs2.Gs2Ranking2.Model.GlobalRankingModel[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Ranking2.Model.GlobalRankingModel>(
                (null as Gs2.Gs2Ranking2.Model.GlobalRankingModel).CacheParentKey(
                    this.NamespaceName,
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
                            callback.Invoke(await GlobalRankingModelsAsync(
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
        public async UniTask<ulong> SubscribeGlobalRankingModelsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeGlobalRankingModelsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Ranking2.Model.GlobalRankingModel[]> callback
        )
        {
            var items = await GlobalRankingModelsAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeGlobalRankingModels(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeGlobalRankingModels(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Ranking2.Model.GlobalRankingModel>(
                (null as Gs2.Gs2Ranking2.Model.GlobalRankingModel).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateGlobalRankingModels(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Ranking2.Model.GlobalRankingModel>(
                (null as Gs2.Gs2Ranking2.Model.GlobalRankingModel).CacheParentKey(
                    this.NamespaceName,
                    null
                )
            );
        }

        public Gs2.Gs2Ranking2.Domain.Model.GlobalRankingModelDomain GlobalRankingModel(
            string rankingName
        ) {
            return new Gs2.Gs2Ranking2.Domain.Model.GlobalRankingModelDomain(
                this._gs2,
                this.NamespaceName,
                rankingName
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Ranking2.Model.GlobalRankingModelMaster> GlobalRankingModelMasters(
            string namePrefix = null
        )
        {
            return new DescribeGlobalRankingModelMastersIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                namePrefix
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Ranking2.Model.GlobalRankingModelMaster> GlobalRankingModelMastersAsync(
        #else
        public DescribeGlobalRankingModelMastersIterator GlobalRankingModelMastersAsync(
        #endif
            string namePrefix = null
        )
        {
            return new DescribeGlobalRankingModelMastersIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                namePrefix
            );
        }

        public ulong SubscribeGlobalRankingModelMasters(
            Action<Gs2.Gs2Ranking2.Model.GlobalRankingModelMaster[]> callback,
            string namePrefix = null
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Ranking2.Model.GlobalRankingModelMaster>(
                (null as Gs2.Gs2Ranking2.Model.GlobalRankingModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                items => callback.Invoke(items
                    .Where(item => namePrefix == null || item.Name.StartsWith(namePrefix))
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
                            callback.Invoke(await GlobalRankingModelMastersAsync(
                                namePrefix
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
        public async UniTask<ulong> SubscribeGlobalRankingModelMastersWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeGlobalRankingModelMastersWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Ranking2.Model.GlobalRankingModelMaster[]> callback,
            string namePrefix = null
        )
        {
            var items = await GlobalRankingModelMastersAsync(
                namePrefix
            ).ToArrayAsync();
            var callbackId = SubscribeGlobalRankingModelMasters(
                callback,
                namePrefix
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeGlobalRankingModelMasters(
            ulong callbackId,
            string namePrefix = null
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Ranking2.Model.GlobalRankingModelMaster>(
                (null as Gs2.Gs2Ranking2.Model.GlobalRankingModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateGlobalRankingModelMasters(
            string namePrefix = null
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Ranking2.Model.GlobalRankingModelMaster>(
                (null as Gs2.Gs2Ranking2.Model.GlobalRankingModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                )
            );
        }

        public Gs2.Gs2Ranking2.Domain.Model.GlobalRankingModelMasterDomain GlobalRankingModelMaster(
            string rankingName
        ) {
            return new Gs2.Gs2Ranking2.Domain.Model.GlobalRankingModelMasterDomain(
                this._gs2,
                this.NamespaceName,
                rankingName
            );
        }

        public Gs2.Gs2Ranking2.Domain.Model.UserDomain User(
            string userId
        ) {
            return new Gs2.Gs2Ranking2.Domain.Model.UserDomain(
                this._gs2,
                this.NamespaceName,
                userId
            );
        }

        public UserAccessTokenDomain AccessToken(
            AccessToken accessToken
        ) {
            return new UserAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                accessToken
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Ranking2.Model.SubscribeRankingModel> SubscribeRankingModels(
        )
        {
            return new DescribeSubscribeRankingModelsIterator(
                this._gs2,
                this._client,
                this.NamespaceName
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Ranking2.Model.SubscribeRankingModel> SubscribeRankingModelsAsync(
        #else
        public DescribeSubscribeRankingModelsIterator SubscribeRankingModelsAsync(
        #endif
        )
        {
            return new DescribeSubscribeRankingModelsIterator(
                this._gs2,
                this._client,
                this.NamespaceName
            );
        }

        public ulong SubscribeSubscribeRankingModels(
            Action<Gs2.Gs2Ranking2.Model.SubscribeRankingModel[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Ranking2.Model.SubscribeRankingModel>(
                (null as Gs2.Gs2Ranking2.Model.SubscribeRankingModel).CacheParentKey(
                    this.NamespaceName,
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
                            callback.Invoke(await SubscribeRankingModelsAsync(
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
        public async UniTask<ulong> SubscribeSubscribeRankingModelsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeSubscribeRankingModelsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Ranking2.Model.SubscribeRankingModel[]> callback
        )
        {
            var items = await SubscribeRankingModelsAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeSubscribeRankingModels(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeSubscribeRankingModels(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Ranking2.Model.SubscribeRankingModel>(
                (null as Gs2.Gs2Ranking2.Model.SubscribeRankingModel).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateSubscribeRankingModels(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Ranking2.Model.SubscribeRankingModel>(
                (null as Gs2.Gs2Ranking2.Model.SubscribeRankingModel).CacheParentKey(
                    this.NamespaceName,
                    null
                )
            );
        }

        public Gs2.Gs2Ranking2.Domain.Model.SubscribeRankingModelDomain SubscribeRankingModel(
            string rankingName
        ) {
            return new Gs2.Gs2Ranking2.Domain.Model.SubscribeRankingModelDomain(
                this._gs2,
                this.NamespaceName,
                rankingName
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Ranking2.Model.SubscribeRankingModelMaster> SubscribeRankingModelMasters(
            string namePrefix = null
        )
        {
            return new DescribeSubscribeRankingModelMastersIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                namePrefix
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Ranking2.Model.SubscribeRankingModelMaster> SubscribeRankingModelMastersAsync(
        #else
        public DescribeSubscribeRankingModelMastersIterator SubscribeRankingModelMastersAsync(
        #endif
            string namePrefix = null
        )
        {
            return new DescribeSubscribeRankingModelMastersIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                namePrefix
            );
        }

        public ulong SubscribeSubscribeRankingModelMasters(
            Action<Gs2.Gs2Ranking2.Model.SubscribeRankingModelMaster[]> callback,
            string namePrefix = null
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Ranking2.Model.SubscribeRankingModelMaster>(
                (null as Gs2.Gs2Ranking2.Model.SubscribeRankingModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                items => callback.Invoke(items
                    .Where(item => namePrefix == null || item.Name.StartsWith(namePrefix))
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
                            callback.Invoke(await SubscribeRankingModelMastersAsync(
                                namePrefix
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
        public async UniTask<ulong> SubscribeSubscribeRankingModelMastersWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeSubscribeRankingModelMastersWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Ranking2.Model.SubscribeRankingModelMaster[]> callback,
            string namePrefix = null
        )
        {
            var items = await SubscribeRankingModelMastersAsync(
                namePrefix
            ).ToArrayAsync();
            var callbackId = SubscribeSubscribeRankingModelMasters(
                callback,
                namePrefix
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeSubscribeRankingModelMasters(
            ulong callbackId,
            string namePrefix = null
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Ranking2.Model.SubscribeRankingModelMaster>(
                (null as Gs2.Gs2Ranking2.Model.SubscribeRankingModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateSubscribeRankingModelMasters(
            string namePrefix = null
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Ranking2.Model.SubscribeRankingModelMaster>(
                (null as Gs2.Gs2Ranking2.Model.SubscribeRankingModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                )
            );
        }

        public Gs2.Gs2Ranking2.Domain.Model.SubscribeRankingModelMasterDomain SubscribeRankingModelMaster(
            string rankingName
        ) {
            return new Gs2.Gs2Ranking2.Domain.Model.SubscribeRankingModelMasterDomain(
                this._gs2,
                this.NamespaceName,
                rankingName
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Ranking2.Model.ClusterRankingModel> ClusterRankingModels(
        )
        {
            return new DescribeClusterRankingModelsIterator(
                this._gs2,
                this._client,
                this.NamespaceName
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Ranking2.Model.ClusterRankingModel> ClusterRankingModelsAsync(
        #else
        public DescribeClusterRankingModelsIterator ClusterRankingModelsAsync(
        #endif
        )
        {
            return new DescribeClusterRankingModelsIterator(
                this._gs2,
                this._client,
                this.NamespaceName
            );
        }

        public ulong SubscribeClusterRankingModels(
            Action<Gs2.Gs2Ranking2.Model.ClusterRankingModel[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Ranking2.Model.ClusterRankingModel>(
                (null as Gs2.Gs2Ranking2.Model.ClusterRankingModel).CacheParentKey(
                    this.NamespaceName,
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
                            callback.Invoke(await ClusterRankingModelsAsync(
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
        public async UniTask<ulong> SubscribeClusterRankingModelsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeClusterRankingModelsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Ranking2.Model.ClusterRankingModel[]> callback
        )
        {
            var items = await ClusterRankingModelsAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeClusterRankingModels(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeClusterRankingModels(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Ranking2.Model.ClusterRankingModel>(
                (null as Gs2.Gs2Ranking2.Model.ClusterRankingModel).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateClusterRankingModels(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Ranking2.Model.ClusterRankingModel>(
                (null as Gs2.Gs2Ranking2.Model.ClusterRankingModel).CacheParentKey(
                    this.NamespaceName,
                    null
                )
            );
        }

        public Gs2.Gs2Ranking2.Domain.Model.ClusterRankingModelDomain ClusterRankingModel(
            string rankingName
        ) {
            return new Gs2.Gs2Ranking2.Domain.Model.ClusterRankingModelDomain(
                this._gs2,
                this.NamespaceName,
                rankingName
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Ranking2.Model.IgnoreUser> IgnoreUsers(
        )
        {
            return new DescribeIgnoreUsersIterator(
                this._gs2,
                this._client,
                this.NamespaceName
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Ranking2.Model.IgnoreUser> IgnoreUsersAsync(
        #else
        public DescribeIgnoreUsersIterator IgnoreUsersAsync(
        #endif
        )
        {
            return new DescribeIgnoreUsersIterator(
                this._gs2,
                this._client,
                this.NamespaceName
            );
        }

        public ulong SubscribeIgnoreUsers(
            Action<Gs2.Gs2Ranking2.Model.IgnoreUser[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Ranking2.Model.IgnoreUser>(
                (null as Gs2.Gs2Ranking2.Model.IgnoreUser).CacheParentKey(
                    this.NamespaceName,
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
                            callback.Invoke(await IgnoreUsersAsync(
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
        public async UniTask<ulong> SubscribeIgnoreUsersWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeIgnoreUsersWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Ranking2.Model.IgnoreUser[]> callback
        )
        {
            var items = await IgnoreUsersAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeIgnoreUsers(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeIgnoreUsers(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Ranking2.Model.IgnoreUser>(
                (null as Gs2.Gs2Ranking2.Model.IgnoreUser).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateIgnoreUsers(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Ranking2.Model.IgnoreUser>(
                (null as Gs2.Gs2Ranking2.Model.IgnoreUser).CacheParentKey(
                    this.NamespaceName,
                    null
                )
            );
        }

        public Gs2.Gs2Ranking2.Domain.Model.IgnoreUserDomain IgnoreUser(
            string userId
        ) {
            return new Gs2.Gs2Ranking2.Domain.Model.IgnoreUserDomain(
                this._gs2,
                this.NamespaceName,
                userId
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Ranking2.Model.RankingReset> RankingResets(
        )
        {
            return new DescribeRankingResetsIterator(
                this._gs2,
                this._client,
                this.NamespaceName
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Ranking2.Model.RankingReset> RankingResetsAsync(
        #else
        public DescribeRankingResetsIterator RankingResetsAsync(
        #endif
        )
        {
            return new DescribeRankingResetsIterator(
                this._gs2,
                this._client,
                this.NamespaceName
            );
        }

        public ulong SubscribeRankingResets(
            Action<Gs2.Gs2Ranking2.Model.RankingReset[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Ranking2.Model.RankingReset>(
                (null as Gs2.Gs2Ranking2.Model.RankingReset).CacheParentKey(
                    this.NamespaceName,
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
                            callback.Invoke(await RankingResetsAsync(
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
        public async UniTask<ulong> SubscribeRankingResetsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeRankingResetsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Ranking2.Model.RankingReset[]> callback
        )
        {
            var items = await RankingResetsAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeRankingResets(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeRankingResets(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Ranking2.Model.RankingReset>(
                (null as Gs2.Gs2Ranking2.Model.RankingReset).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateRankingResets(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Ranking2.Model.RankingReset>(
                (null as Gs2.Gs2Ranking2.Model.RankingReset).CacheParentKey(
                    this.NamespaceName,
                    null
                )
            );
        }

        public Gs2.Gs2Ranking2.Domain.Model.RankingResetDomain RankingReset(
            string rankingType,
            string rankingName,
            long? season
        ) {
            return new Gs2.Gs2Ranking2.Domain.Model.RankingResetDomain(
                this._gs2,
                this.NamespaceName,
                rankingType,
                rankingName,
                season
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Ranking2.Model.ClusterRankingModelMaster> ClusterRankingModelMasters(
            string namePrefix = null
        )
        {
            return new DescribeClusterRankingModelMastersIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                namePrefix
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Ranking2.Model.ClusterRankingModelMaster> ClusterRankingModelMastersAsync(
        #else
        public DescribeClusterRankingModelMastersIterator ClusterRankingModelMastersAsync(
        #endif
            string namePrefix = null
        )
        {
            return new DescribeClusterRankingModelMastersIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                namePrefix
            );
        }

        public ulong SubscribeClusterRankingModelMasters(
            Action<Gs2.Gs2Ranking2.Model.ClusterRankingModelMaster[]> callback,
            string namePrefix = null
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Ranking2.Model.ClusterRankingModelMaster>(
                (null as Gs2.Gs2Ranking2.Model.ClusterRankingModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                items => callback.Invoke(items
                    .Where(item => namePrefix == null || item.Name.StartsWith(namePrefix))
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
                            callback.Invoke(await ClusterRankingModelMastersAsync(
                                namePrefix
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
        public async UniTask<ulong> SubscribeClusterRankingModelMastersWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeClusterRankingModelMastersWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Ranking2.Model.ClusterRankingModelMaster[]> callback,
            string namePrefix = null
        )
        {
            var items = await ClusterRankingModelMastersAsync(
                namePrefix
            ).ToArrayAsync();
            var callbackId = SubscribeClusterRankingModelMasters(
                callback,
                namePrefix
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeClusterRankingModelMasters(
            ulong callbackId,
            string namePrefix = null
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Ranking2.Model.ClusterRankingModelMaster>(
                (null as Gs2.Gs2Ranking2.Model.ClusterRankingModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateClusterRankingModelMasters(
            string namePrefix = null
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Ranking2.Model.ClusterRankingModelMaster>(
                (null as Gs2.Gs2Ranking2.Model.ClusterRankingModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                )
            );
        }

        public Gs2.Gs2Ranking2.Domain.Model.ClusterRankingModelMasterDomain ClusterRankingModelMaster(
            string rankingName
        ) {
            return new Gs2.Gs2Ranking2.Domain.Model.ClusterRankingModelMasterDomain(
                this._gs2,
                this.NamespaceName,
                rankingName
            );
        }

    }

    public partial class NamespaceDomain {

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Ranking2.Domain.Model.NamespaceDomain> GetStatusFuture(
            GetNamespaceStatusRequest request
        ) => GetStatusAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Ranking2.Domain.Model.NamespaceDomain> GetStatusAsync(
        #else
        public async Task<Gs2.Gs2Ranking2.Domain.Model.NamespaceDomain> GetStatusAsync(
        #endif
            GetNamespaceStatusRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.GetNamespaceStatusAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;
            this.Status = domain.Status = result?.Status;
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        private IFuture<Gs2.Gs2Ranking2.Model.Namespace> GetFuture(
            GetNamespaceRequest request
        ) => GetAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        private async UniTask<Gs2.Gs2Ranking2.Model.Namespace> GetAsync(
        #else
        private async Task<Gs2.Gs2Ranking2.Model.Namespace> GetAsync(
        #endif
            GetNamespaceRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.GetNamespaceAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            return result?.Item;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Ranking2.Domain.Model.NamespaceDomain> UpdateFuture(
            UpdateNamespaceRequest request
        ) => UpdateAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Ranking2.Domain.Model.NamespaceDomain> UpdateAsync(
        #else
        public async Task<Gs2.Gs2Ranking2.Domain.Model.NamespaceDomain> UpdateAsync(
        #endif
            UpdateNamespaceRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.UpdateNamespaceAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Ranking2.Domain.Model.NamespaceDomain> DeleteFuture(
            DeleteNamespaceRequest request
        ) => DeleteAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Ranking2.Domain.Model.NamespaceDomain> DeleteAsync(
        #else
        public async Task<Gs2.Gs2Ranking2.Domain.Model.NamespaceDomain> DeleteAsync(
        #endif
            DeleteNamespaceRequest request
        ) {
            try {
                request = request
                    .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                    .WithNamespaceName(this.NamespaceName);
                var result = await request.InvokeAsync(
                    _gs2.Cache,
                    null,
                    null,
                    () => this._client.DeleteNamespaceAsync(request)
                );
                _gs2.UpdateCacheFromScriptTransactionResults(
                    result?.Metadata,
                    null
                );
            }
            catch (NotFoundException e) {}
            var domain = this;
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Ranking2.Domain.Model.GlobalRankingModelMasterDomain> CreateGlobalRankingModelMasterFuture(
            CreateGlobalRankingModelMasterRequest request
        ) => CreateGlobalRankingModelMasterAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Ranking2.Domain.Model.GlobalRankingModelMasterDomain> CreateGlobalRankingModelMasterAsync(
        #else
        public async Task<Gs2.Gs2Ranking2.Domain.Model.GlobalRankingModelMasterDomain> CreateGlobalRankingModelMasterAsync(
        #endif
            CreateGlobalRankingModelMasterRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.CreateGlobalRankingModelMasterAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2Ranking2.Domain.Model.GlobalRankingModelMasterDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.Name
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Ranking2.Domain.Model.SubscribeRankingModelMasterDomain> CreateSubscribeRankingModelMasterFuture(
            CreateSubscribeRankingModelMasterRequest request
        ) => CreateSubscribeRankingModelMasterAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Ranking2.Domain.Model.SubscribeRankingModelMasterDomain> CreateSubscribeRankingModelMasterAsync(
        #else
        public async Task<Gs2.Gs2Ranking2.Domain.Model.SubscribeRankingModelMasterDomain> CreateSubscribeRankingModelMasterAsync(
        #endif
            CreateSubscribeRankingModelMasterRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.CreateSubscribeRankingModelMasterAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2Ranking2.Domain.Model.SubscribeRankingModelMasterDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.Name
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Ranking2.Domain.Model.ClusterRankingModelMasterDomain> CreateClusterRankingModelMasterFuture(
            CreateClusterRankingModelMasterRequest request
        ) => CreateClusterRankingModelMasterAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Ranking2.Domain.Model.ClusterRankingModelMasterDomain> CreateClusterRankingModelMasterAsync(
        #else
        public async Task<Gs2.Gs2Ranking2.Domain.Model.ClusterRankingModelMasterDomain> CreateClusterRankingModelMasterAsync(
        #endif
            CreateClusterRankingModelMasterRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.CreateClusterRankingModelMasterAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2Ranking2.Domain.Model.ClusterRankingModelMasterDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.Name
            );

            return domain;
        }

    }

    public partial class NamespaceDomain {

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Ranking2.Model.Namespace> ModelFuture() => ModelAsync().ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Ranking2.Model.Namespace> ModelAsync()
        #else
        public async Task<Gs2.Gs2Ranking2.Model.Namespace> ModelAsync()
        #endif
        {
            // Read without the lock first: a cached value does not need to wait for anyone.
            var (cached, isCached) = (null as Gs2.Gs2Ranking2.Model.Namespace).GetCache(
                this._gs2.Cache,
                this.NamespaceName,
                null
            );
            if (isCached) {
                return cached;
            }
            using (await this._gs2.Cache.GetLockObject<Gs2.Gs2Ranking2.Model.Namespace>(
                        (null as Gs2.Gs2Ranking2.Model.Namespace).CacheParentKey(
                            null
                        ),
                        (null as Gs2.Gs2Ranking2.Model.Namespace).CacheKey(
                            this.NamespaceName
                        )
                    ).LockAsync()) {
                var (value, find) = (null as Gs2.Gs2Ranking2.Model.Namespace).GetCache(
                    this._gs2.Cache,
                    this.NamespaceName,
                    null
                );
                if (find) {
                    return value;
                }
                return await (null as Gs2.Gs2Ranking2.Model.Namespace).FetchAsync(
                    this._gs2.Cache,
                    this.NamespaceName,
                    null,
                    () => this.GetAsync(
                        new GetNamespaceRequest()
                    )
                );
            }
        }

        #if UNITY_2017_1_OR_NEWER
            #if GS2_ENABLE_UNITASK
        [Obsolete("The name has been changed to ModelAsync.")]
        public UniTask<Gs2.Gs2Ranking2.Model.Namespace> Model() => ModelAsync();
            #else
        [Obsolete("The name has been changed to ModelFuture.")]
        public IFuture<Gs2.Gs2Ranking2.Model.Namespace> Model() => ModelFuture();
            #endif
        #else
        [Obsolete("The name has been changed to ModelAsync.")]
        public Task<Gs2.Gs2Ranking2.Model.Namespace> Model() => ModelAsync();
        #endif


        public void Invalidate()
        {
            (null as Gs2.Gs2Ranking2.Model.Namespace).DeleteCache(
                this._gs2.Cache,
                this.NamespaceName,
                null
            );
        }

        public ulong Subscribe(Action<Gs2.Gs2Ranking2.Model.Namespace> callback)
        {
            return this._gs2.Cache.Subscribe(
                (null as Gs2.Gs2Ranking2.Model.Namespace).CacheParentKey(
                    null
                ),
                (null as Gs2.Gs2Ranking2.Model.Namespace).CacheKey(
                    this.NamespaceName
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
                            await ModelAsync();
                        }
                        catch (System.Exception) {
                            // ignored
                        }
                    }
                    Impl().Forget();
                }
            );
        }

        public void Unsubscribe(ulong callbackId)
        {
            this._gs2.Cache.Unsubscribe<Gs2.Gs2Ranking2.Model.Namespace>(
                (null as Gs2.Gs2Ranking2.Model.Namespace).CacheParentKey(
                    null
                ),
                (null as Gs2.Gs2Ranking2.Model.Namespace).CacheKey(
                    this.NamespaceName
                ),
                callbackId
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Future<ulong> SubscribeWithInitialCallFuture(Action<Gs2.Gs2Ranking2.Model.Namespace> callback) =>
            SubscribeWithInitialCallAsync(callback).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2Ranking2.Model.Namespace> callback)
        #else
        public async Task<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2Ranking2.Model.Namespace> callback)
        #endif
        {
            var item = await ModelAsync();
            var callbackId = Subscribe(callback);
            callback.Invoke(item);
            return callbackId;
        }

    }
}
