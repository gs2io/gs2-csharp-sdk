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
using Gs2.Gs2Friend.Domain.Iterator;
using Gs2.Gs2Friend.Model.Cache;
using Gs2.Gs2Friend.Request;
using Gs2.Gs2Friend.Result;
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

namespace Gs2.Gs2Friend.Domain.Model
{

    public partial class BlackListAccessTokenDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2FriendRestClient _client;
        public string NamespaceName { get; } = null!;
        public AccessToken AccessToken { get; }
        public string UserId => this.AccessToken.UserId;
        public string NewContextStack { get; set; } = null!; /* diff +++ */
        private Gs2.Gs2Friend.Model.BlackList _newBlackList; /* diff +++ */
/* diff +++ start */

        // 新しいコンテキストスタックを、以後の要求に付ける Gs2 を作る。
        // セッションは共有するが、コンテキストスタックで API の応答が変わるのでキャッシュは共有しない
        public Gs2.Core.Domain.Gs2 CreateGs2WithNewContextStack() {
            var newGs2 = new Core.Domain.Gs2(
                this._gs2.RestSession,
                this._gs2.WebSocketSession,
                this._gs2.DistributorNamespaceName
            );
            newGs2.DefaultContextStack = this.NewContextStack;
            // 新しいコンテキストスタックと一緒に返ってきたブラックリストは、新しい Gs2 にも反映する
            this._newBlackList?.PutCache(
                newGs2.Cache,
                this.NamespaceName,
                this.UserId,
                this.AccessToken?.TimeOffset
            );
            return newGs2;
        }
/* diff +++ end */

        public BlackListAccessTokenDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            AccessToken accessToken
        ) {
            this._gs2 = gs2;
            this._client = new Gs2FriendRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.AccessToken = accessToken;
        }

        #if UNITY_2017_1_OR_NEWER
/* diff --- start
        public IFuture<Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain> ApplyFuture(
 diff --- end */
        public IFuture<Gs2.Core.Domain.Gs2> ApplyFuture( /* diff +++ */
            ApplyBlackListRequest request
        ) => ApplyAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
/* diff --- start
        public async UniTask<Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain> ApplyAsync(
 diff --- end */
        public async UniTask<Gs2.Core.Domain.Gs2> ApplyAsync( /* diff +++ */
        #else
/* diff --- start
        public async Task<Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain> ApplyAsync(
 diff --- end */
        public async Task<Gs2.Core.Domain.Gs2> ApplyAsync( /* diff +++ */
        #endif
            ApplyBlackListRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.ApplyBlackListAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = this;
            domain.NewContextStack = result?.NewContextStack;
            domain._newBlackList = result?.Item; /* diff +++ */

/* diff --- start
            return domain;
 diff --- end */
            return domain.CreateGs2WithNewContextStack(); /* diff +++ */
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain> RegisterFuture(
            RegisterBlackListRequest request
        ) => RegisterAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain> RegisterAsync(
        #else
        public async Task<Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain> RegisterAsync(
        #endif
            RegisterBlackListRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.RegisterBlackListAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = this;
            domain.NewContextStack = result?.NewContextStack;
            domain._newBlackList = result?.Item; /* diff +++ */

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain> UnregisterFuture(
            UnregisterBlackListRequest request
        ) => UnregisterAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain> UnregisterAsync(
        #else
        public async Task<Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain> UnregisterAsync(
        #endif
            UnregisterBlackListRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.UnregisterBlackListAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = this;
            domain.NewContextStack = result?.NewContextStack;
            domain._newBlackList = result?.Item; /* diff +++ */

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Friend.Model.BlackList> ModelFuture() => ModelAsync().ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Friend.Model.BlackList> ModelAsync()
        #else
        public async Task<Gs2.Gs2Friend.Model.BlackList> ModelAsync()
        #endif
        {
            // Read without the lock first: a cached value does not need to wait for anyone.
            var (cached, isCached) = (null as Gs2.Gs2Friend.Model.BlackList).GetCache(
                this._gs2.Cache,
                this.NamespaceName,
                this.UserId,
                this.AccessToken?.TimeOffset
            );
            if (isCached) {
                return cached;
            }
            using (await this._gs2.Cache.GetLockObject<Gs2.Gs2Friend.Model.BlackList>(
                        (null as Gs2.Gs2Friend.Model.BlackList).CacheParentKey(
                            this.NamespaceName,
                            this.UserId,
                            this.AccessToken?.TimeOffset
                        ),
                        (null as Gs2.Gs2Friend.Model.BlackList).CacheKey(
                        )
                    ).LockAsync()) {
                var (value, find) = (null as Gs2.Gs2Friend.Model.BlackList).GetCache(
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
        public UniTask<Gs2.Gs2Friend.Model.BlackList> Model() => ModelAsync();
            #else
        [Obsolete("The name has been changed to ModelFuture.")]
        public IFuture<Gs2.Gs2Friend.Model.BlackList> Model() => ModelFuture();
            #endif
        #else
        [Obsolete("The name has been changed to ModelAsync.")]
        public Task<Gs2.Gs2Friend.Model.BlackList> Model() => ModelAsync();
        #endif


        public void Invalidate()
        {
            (null as Gs2.Gs2Friend.Model.BlackList).DeleteCache(
                this._gs2.Cache,
                this.NamespaceName,
                this.UserId,
                this.AccessToken?.TimeOffset
            );
        }

        public ulong Subscribe(Action<Gs2.Gs2Friend.Model.BlackList> callback)
        {
            return this._gs2.Cache.Subscribe(
                (null as Gs2.Gs2Friend.Model.BlackList).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.AccessToken?.TimeOffset
                ),
                (null as Gs2.Gs2Friend.Model.BlackList).CacheKey(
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
            this._gs2.Cache.Unsubscribe<Gs2.Gs2Friend.Model.BlackList>(
                (null as Gs2.Gs2Friend.Model.BlackList).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.AccessToken?.TimeOffset
                ),
                (null as Gs2.Gs2Friend.Model.BlackList).CacheKey(
                ),
                callbackId
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Future<ulong> SubscribeWithInitialCallFuture(Action<Gs2.Gs2Friend.Model.BlackList> callback) =>
            SubscribeWithInitialCallAsync(callback).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2Friend.Model.BlackList> callback)
        #else
        public async Task<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2Friend.Model.BlackList> callback)
        #endif
        {
            var item = await ModelAsync();
            var callbackId = Subscribe(callback);
            callback.Invoke(item);
            return callbackId;
        }

    }
}
