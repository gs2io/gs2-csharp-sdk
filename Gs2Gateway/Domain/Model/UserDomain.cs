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
using Gs2.Gs2Gateway.Domain.Iterator;
using Gs2.Gs2Gateway.Model.Cache;
using Gs2.Gs2Gateway.Request;
using Gs2.Gs2Gateway.Result;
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

namespace Gs2.Gs2Gateway.Domain.Model
{

    public partial class UserDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2GatewayRestClient _client;
        private readonly Gs2GatewayWebSocketClient _wsclient;
        public string NamespaceName { get; } = null!;
        public string UserId { get; } = null!;
        public string Protocol { get; set; } = null!;
        public string[] SendConnectionIds { get; set; } = null!;
        public string NextPageToken { get; set; } = null!;

        public UserDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            string userId
        ) {
            this._gs2 = gs2;
            this._client = new Gs2GatewayRestClient(
                gs2.RestSession
            );
            this._wsclient = new Gs2GatewayWebSocketClient(
                gs2.WebSocketSession
            );
            this.NamespaceName = namespaceName;
            this.UserId = userId;
        }

        public Gs2.Gs2Gateway.Domain.Model.FirebaseTokenDomain FirebaseToken(
        ) {
            return new Gs2.Gs2Gateway.Domain.Model.FirebaseTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Gateway.Model.WebSocketSession> WebSocketSessions(
            string timeOffsetToken = null
        )
        {
            return new DescribeWebSocketSessionsByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                timeOffsetToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Gateway.Model.WebSocketSession> WebSocketSessionsAsync(
        #else
        public DescribeWebSocketSessionsByUserIdIterator WebSocketSessionsAsync(
        #endif
            string timeOffsetToken = null
        )
        {
            return new DescribeWebSocketSessionsByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                timeOffsetToken
            );
        }

        public ulong SubscribeWebSocketSessions(
            Action<Gs2.Gs2Gateway.Model.WebSocketSession[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Gateway.Model.WebSocketSession>(
                (null as Gs2.Gs2Gateway.Model.WebSocketSession).CacheParentKey(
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
                            callback.Invoke(await WebSocketSessionsAsync(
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
        public async UniTask<ulong> SubscribeWebSocketSessionsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeWebSocketSessionsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Gateway.Model.WebSocketSession[]> callback
        )
        {
            var items = await WebSocketSessionsAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeWebSocketSessions(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeWebSocketSessions(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Gateway.Model.WebSocketSession>(
                (null as Gs2.Gs2Gateway.Model.WebSocketSession).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateWebSocketSessions(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Gateway.Model.WebSocketSession>(
                (null as Gs2.Gs2Gateway.Model.WebSocketSession).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                )
            );
        }

        public Gs2.Gs2Gateway.Domain.Model.WebSocketSessionDomain WebSocketSession(
        ) {
            return new Gs2.Gs2Gateway.Domain.Model.WebSocketSessionDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId
            );
        }

    }

    public partial class UserDomain {

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Gateway.Domain.Model.UserDomain> SendNotificationFuture(
            SendNotificationRequest request
        ) => SendNotificationAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Gateway.Domain.Model.UserDomain> SendNotificationAsync(
        #else
        public async Task<Gs2.Gs2Gateway.Domain.Model.UserDomain> SendNotificationAsync(
        #endif
            SendNotificationRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.SendNotificationAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;
            this.Protocol = domain.Protocol = result?.Protocol;
            this.SendConnectionIds = domain.SendConnectionIds = result?.SendConnectionIds;
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Gateway.Domain.Model.WebSocketSessionDomain[]> DisconnectFuture(
            DisconnectByUserIdRequest request
        ) => DisconnectAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Gateway.Domain.Model.WebSocketSessionDomain[]> DisconnectAsync(
        #else
        public async Task<Gs2.Gs2Gateway.Domain.Model.WebSocketSessionDomain[]> DisconnectAsync(
        #endif
            DisconnectByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.DisconnectByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = result?.Items?.Select(v => new Gs2.Gs2Gateway.Domain.Model.WebSocketSessionDomain(
                this._gs2,
                v?.NamespaceName,
                v?.UserId
            )).ToArray() ?? Array.Empty<Gs2.Gs2Gateway.Domain.Model.WebSocketSessionDomain>();
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Gateway.Domain.Model.UserDomain> DisconnectAllFuture(
            DisconnectAllRequest request
        ) => DisconnectAllAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Gateway.Domain.Model.UserDomain> DisconnectAllAsync(
        #else
        public async Task<Gs2.Gs2Gateway.Domain.Model.UserDomain> DisconnectAllAsync(
        #endif
            DisconnectAllRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.DisconnectAllAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;
            return domain;
        }

    }

    public partial class UserDomain {

    }
}
