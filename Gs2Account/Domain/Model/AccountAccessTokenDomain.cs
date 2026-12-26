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
using Gs2.Gs2Account.Domain.Iterator;
using Gs2.Gs2Account.Model.Cache;
using Gs2.Gs2Account.Request;
using Gs2.Gs2Account.Result;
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

namespace Gs2.Gs2Account.Domain.Model
{

    public partial class AccountAccessTokenDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2AccountRestClient _client;
        public string NamespaceName { get; } = null!;
        public AccessToken AccessToken { get; }
        public string UserId => this.AccessToken.UserId;
        public Gs2.Gs2Account.Model.BanStatus[] BanStatuses { get; set; } = null!;
        public string Body { get; set; } = null!;
        public string Signature { get; set; } = null!;
        public string Token { get; set; } = null!;
        public long? Expire { get; set; } = null!;
        public string Password { get; set; } = null!;
/* diff --- start
        public string AuthorizationUrl { get; set; } = null!;
 diff --- end */
        public string NextPageToken { get; set; } = null!;

        public AccountAccessTokenDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            AccessToken accessToken
        ) {
            this._gs2 = gs2;
            this._client = new Gs2AccountRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.AccessToken = accessToken;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountAccessTokenDomain> RequestDeletionFuture(
            RequestDeletionRequest request
        ) => RequestDeletionAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountAccessTokenDomain> RequestDeletionAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountAccessTokenDomain> RequestDeletionAsync(
        #endif
            RequestDeletionRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.RequestDeletionAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountAccessTokenDomain> ExecuteDeletionFuture(
            ExecuteDeletionRequest request
        ) => ExecuteDeletionAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountAccessTokenDomain> ExecuteDeletionAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountAccessTokenDomain> ExecuteDeletionAsync(
        #endif
            ExecuteDeletionRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.ExecuteDeletionAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain> IssueTakeOverCodeFuture(
            IssueTakeOverCodeRequest request
        ) => IssueTakeOverCodeAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain> IssueTakeOverCodeAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain> IssueTakeOverCodeAsync(
        #endif
            IssueTakeOverCodeRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.IssueTakeOverCodeAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = new Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                result?.Item?.Type
            );
            domain.Password = result?.Password;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain> UpdateTakeOverOpenIdConnectFuture(
            UpdateTakeOverOpenIdConnectRequest request
        ) => UpdateTakeOverOpenIdConnectAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain> UpdateTakeOverOpenIdConnectAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain> UpdateTakeOverOpenIdConnectAsync(
        #endif
            UpdateTakeOverOpenIdConnectRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.UpdateTakeOverOpenIdConnectAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = new Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                result?.Item?.Type
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain> DeleteTakeOverFuture(
            DeleteTakeOverRequest request
        ) => DeleteTakeOverAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain> DeleteTakeOverAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain> DeleteTakeOverAsync(
        #endif
            DeleteTakeOverRequest request
        ) {
/* diff --- start
            try {
                request = request
                    .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                    .WithNamespaceName(this.NamespaceName)
                    .WithAccessToken(this.AccessToken?.Token);
                var result = await request.InvokeAsync(
                    _gs2.Cache,
                    this.UserId,
                    this.AccessToken?.TimeOffset,
                    () => this._client.DeleteTakeOverAsync(request)
                );
                _gs2.UpdateCacheFromScriptTransactionResults(
                    result?.Metadata,
                    this.AccessToken?.TimeOffset
                );
            }
            catch (NotFoundException e) {}
 diff --- end */
/* diff +++ start */
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.DeleteTakeOverAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
/* diff +++ end */
            var domain = new Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                result?.Item?.Type
            );
            return domain;
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Account.Model.TakeOver> TakeOvers(
        )
        {
            return new DescribeTakeOversIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Account.Model.TakeOver> TakeOversAsync(
        #else
        public DescribeTakeOversIterator TakeOversAsync(
        #endif
        )
        {
            return new DescribeTakeOversIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken
            );
        }

        public ulong SubscribeTakeOvers(
            Action<Gs2.Gs2Account.Model.TakeOver[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Account.Model.TakeOver>(
                (null as Gs2.Gs2Account.Model.TakeOver).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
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
                            callback.Invoke(await TakeOversAsync(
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
        public async UniTask<ulong> SubscribeTakeOversWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeTakeOversWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Account.Model.TakeOver[]> callback
        )
        {
            var items = await TakeOversAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeTakeOvers(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeTakeOvers(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Account.Model.TakeOver>(
                (null as Gs2.Gs2Account.Model.TakeOver).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.AccessToken?.TimeOffset
                ),
                callbackId
            );
        }

        public void InvalidateTakeOvers(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Account.Model.TakeOver>(
                (null as Gs2.Gs2Account.Model.TakeOver).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.AccessToken?.TimeOffset
                )
            );
        }

        public Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain TakeOver(
            int? type
        ) {
            return new Gs2.Gs2Account.Domain.Model.TakeOverAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                type
            );
        }

        public Gs2.Gs2Account.Domain.Model.DataOwnerAccessTokenDomain DataOwner(
        ) {
            return new Gs2.Gs2Account.Domain.Model.DataOwnerAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Account.Model.PlatformId> PlatformIds(
        )
        {
            return new DescribePlatformIdsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Account.Model.PlatformId> PlatformIdsAsync(
        #else
        public DescribePlatformIdsIterator PlatformIdsAsync(
        #endif
        )
        {
            return new DescribePlatformIdsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken
            );
        }

        public ulong SubscribePlatformIds(
            Action<Gs2.Gs2Account.Model.PlatformId[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Account.Model.PlatformId>(
                (null as Gs2.Gs2Account.Model.PlatformId).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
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
                            callback.Invoke(await PlatformIdsAsync(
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
        public async UniTask<ulong> SubscribePlatformIdsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribePlatformIdsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Account.Model.PlatformId[]> callback
        )
        {
            var items = await PlatformIdsAsync(
            ).ToArrayAsync();
            var callbackId = SubscribePlatformIds(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribePlatformIds(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Account.Model.PlatformId>(
                (null as Gs2.Gs2Account.Model.PlatformId).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.AccessToken?.TimeOffset
                ),
                callbackId
            );
        }

        public void InvalidatePlatformIds(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Account.Model.PlatformId>(
                (null as Gs2.Gs2Account.Model.PlatformId).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.AccessToken?.TimeOffset
                )
            );
        }

        public Gs2.Gs2Account.Domain.Model.PlatformIdAccessTokenDomain PlatformId(
            int? type
        ) {
            return new Gs2.Gs2Account.Domain.Model.PlatformIdAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
/* diff --- start
                type,
                userIdentifier
 diff --- end */
                type /* diff +++ */
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Model.Account> ModelFuture() => ModelAsync().ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Model.Account> ModelAsync()
        #else
        public async Task<Gs2.Gs2Account.Model.Account> ModelAsync()
        #endif
        {
            // Read without the lock first: a cached value does not need to wait for anyone.
            var (cached, isCached) = (null as Gs2.Gs2Account.Model.Account).GetCache(
                this._gs2.Cache,
                this.NamespaceName,
                this.UserId,
                this.AccessToken?.TimeOffset
            );
            if (isCached) {
                return cached;
            }
            using (await this._gs2.Cache.GetLockObject<Gs2.Gs2Account.Model.Account>(
                        (null as Gs2.Gs2Account.Model.Account).CacheParentKey(
                            this.NamespaceName,
                            this.AccessToken?.TimeOffset
                        ),
                        (null as Gs2.Gs2Account.Model.Account).CacheKey(
                            this.UserId
                        )
                    ).LockAsync()) {
                var (value, find) = (null as Gs2.Gs2Account.Model.Account).GetCache(
                    this._gs2.Cache,
                    this.NamespaceName,
                    this.UserId,
                    this.AccessToken?.TimeOffset
                );
                if (find) {
                    return value;
                }
                return null;
            }
        }

        #if UNITY_2017_1_OR_NEWER
            #if GS2_ENABLE_UNITASK
        [Obsolete("The name has been changed to ModelAsync.")]
/* diff --- start
        public UniTask<Gs2.Gs2Account.Model.Account> Model() => ModelAsync();
 diff --- end */
/* diff +++ start */
        public async UniTask<Gs2.Gs2Account.Model.Account> Model()
        {
            return await ModelAsync();
        }
/* diff +++ end */
            #else
        [Obsolete("The name has been changed to ModelFuture.")]
/* diff --- start
        public IFuture<Gs2.Gs2Account.Model.Account> Model() => ModelFuture();
 diff --- end */
/* diff +++ start */
        public IFuture<Gs2.Gs2Account.Model.Account> Model()
        {
            return ModelFuture();
        }
/* diff +++ end */
            #endif
        #else
        [Obsolete("The name has been changed to ModelAsync.")]
/* diff --- start
        public Task<Gs2.Gs2Account.Model.Account> Model() => ModelAsync();
 diff --- end */
/* diff +++ start */
        public async Task<Gs2.Gs2Account.Model.Account> Model()
        {
            return await ModelAsync();
        }
/* diff +++ end */
        #endif


        public void Invalidate()
        {
            (null as Gs2.Gs2Account.Model.Account).DeleteCache(
                this._gs2.Cache,
                this.NamespaceName,
                this.UserId,
                this.AccessToken?.TimeOffset
            );
        }

        public ulong Subscribe(Action<Gs2.Gs2Account.Model.Account> callback)
        {
            return this._gs2.Cache.Subscribe(
                (null as Gs2.Gs2Account.Model.Account).CacheParentKey(
                    this.NamespaceName,
                    this.AccessToken?.TimeOffset
                ),
                (null as Gs2.Gs2Account.Model.Account).CacheKey(
                    this.UserId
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
            this._gs2.Cache.Unsubscribe<Gs2.Gs2Account.Model.Account>(
                (null as Gs2.Gs2Account.Model.Account).CacheParentKey(
                    this.NamespaceName,
                    this.AccessToken?.TimeOffset
                ),
                (null as Gs2.Gs2Account.Model.Account).CacheKey(
                    this.UserId
                ),
                callbackId
            );
        }

        #if UNITY_2017_1_OR_NEWER
/* diff --- start
        public Gs2Future<ulong> SubscribeWithInitialCallFuture(Action<Gs2.Gs2Account.Model.Account> callback) =>
            SubscribeWithInitialCallAsync(callback).ToGs2Future();
 diff --- end */
        public Gs2Future<ulong> SubscribeWithInitialCallFuture(Action<Gs2.Gs2Account.Model.Account> callback) => SubscribeWithInitialCallAsync(callback).ToGs2Future(); /* diff +++ */
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2Account.Model.Account> callback)
        #else
        public async Task<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2Account.Model.Account> callback)
        #endif
        {
            var item = await ModelAsync();
            var callbackId = Subscribe(callback);
            callback.Invoke(item);
            return callbackId;
        }

    }
}
