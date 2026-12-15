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
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Gs2.Core.Model;
using Gs2.Core.Net;
using Gs2.Gs2Chat.Domain.Iterator;
using Gs2.Gs2Chat.Model.Cache;
using Gs2.Gs2Chat.Request;
using Gs2.Gs2Chat.Result;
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

namespace Gs2.Gs2Chat.Domain.Model
{

    public partial class UserAccessTokenDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2ChatRestClient _client;
        public string NamespaceName { get; } = null!;
        public AccessToken AccessToken { get; }
        public string UserId => this.AccessToken.UserId;
        public string NextPageToken { get; set; } = null!;

        public UserAccessTokenDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            AccessToken accessToken
        ) {
            this._gs2 = gs2;
            this._client = new Gs2ChatRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.AccessToken = accessToken;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Chat.Domain.Model.RoomAccessTokenDomain> CreateRoomFuture(
            CreateRoomRequest request
        ) => CreateRoomAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Chat.Domain.Model.RoomAccessTokenDomain> CreateRoomAsync(
        #else
        public async Task<Gs2.Gs2Chat.Domain.Model.RoomAccessTokenDomain> CreateRoomAsync(
        #endif
            CreateRoomRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.CreateRoomAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = new Gs2.Gs2Chat.Domain.Model.RoomAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                result?.Item?.Name,
                result?.Item?.Password
            );

            return domain;
        }

        public Gs2.Gs2Chat.Domain.Model.RoomAccessTokenDomain Room(
            string roomName,
            string password = null
        ) {
            return new Gs2.Gs2Chat.Domain.Model.RoomAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                roomName,
                password
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Chat.Model.Subscribe> Subscribes(
            string roomNamePrefix = null
        )
        {
            return new DescribeSubscribesIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken,
                roomNamePrefix
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Chat.Model.Subscribe> SubscribesAsync(
        #else
        public DescribeSubscribesIterator SubscribesAsync(
        #endif
            string roomNamePrefix = null
        )
        {
            return new DescribeSubscribesIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken,
                roomNamePrefix
            );
        }

        public ulong SubscribeSubscribes(
            Action<Gs2.Gs2Chat.Model.Subscribe[]> callback,
            string roomNamePrefix = null
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Chat.Model.Subscribe>(
                (null as Gs2.Gs2Chat.Model.Subscribe).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.AccessToken?.TimeOffset
                ),
                items => callback.Invoke(items
                    .Where(item => roomNamePrefix == null || item.RoomName.StartsWith(roomNamePrefix))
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
                            callback.Invoke(await SubscribesAsync(
                                roomNamePrefix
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
        public async UniTask<ulong> SubscribeSubscribesWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeSubscribesWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Chat.Model.Subscribe[]> callback,
            string roomNamePrefix = null
        )
        {
            var items = await SubscribesAsync(
                roomNamePrefix
            ).ToArrayAsync();
            var callbackId = SubscribeSubscribes(
                callback,
                roomNamePrefix
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeSubscribes(
            ulong callbackId,
            string roomNamePrefix = null
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Chat.Model.Subscribe>(
                (null as Gs2.Gs2Chat.Model.Subscribe).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.AccessToken?.TimeOffset
                ),
                callbackId
            );
        }

        public void InvalidateSubscribes(
            string roomNamePrefix = null
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Chat.Model.Subscribe>(
                (null as Gs2.Gs2Chat.Model.Subscribe).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.AccessToken?.TimeOffset
                )
            );
        }

        public Gs2.Gs2Chat.Domain.Model.SubscribeAccessTokenDomain Subscribe(
            string roomName
        ) {
            return new Gs2.Gs2Chat.Domain.Model.SubscribeAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                roomName
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Chat.Model.PostBan> PostBans(
        )
        {
            return new DescribePostBansIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Chat.Model.PostBan> PostBansAsync(
        #else
        public DescribePostBansIterator PostBansAsync(
        #endif
        )
        {
            return new DescribePostBansIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken
            );
        }

        public ulong SubscribePostBans(
            Action<Gs2.Gs2Chat.Model.PostBan[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Chat.Model.PostBan>(
                (null as Gs2.Gs2Chat.Model.PostBan).CacheParentKey(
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
                            callback.Invoke(await PostBansAsync(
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
        public async UniTask<ulong> SubscribePostBansWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribePostBansWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Chat.Model.PostBan[]> callback
        )
        {
            var items = await PostBansAsync(
            ).ToArrayAsync();
            var callbackId = SubscribePostBans(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribePostBans(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Chat.Model.PostBan>(
                (null as Gs2.Gs2Chat.Model.PostBan).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.AccessToken?.TimeOffset
                ),
                callbackId
            );
        }

        public void InvalidatePostBans(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Chat.Model.PostBan>(
                (null as Gs2.Gs2Chat.Model.PostBan).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    this.AccessToken?.TimeOffset
                )
            );
        }

        public Gs2.Gs2Chat.Domain.Model.PostBanAccessTokenDomain PostBan(
            string postBanName
        ) {
            return new Gs2.Gs2Chat.Domain.Model.PostBanAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                postBanName
            );
        }

    }
}
