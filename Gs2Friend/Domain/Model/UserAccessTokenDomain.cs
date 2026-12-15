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
 *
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

    public partial class UserAccessTokenDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2FriendRestClient _client;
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
            this._client = new Gs2FriendRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.AccessToken = accessToken;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Friend.Domain.Model.UserAccessTokenDomain> VerifyFollowFuture(
            VerifyFollowRequest request
        ) => VerifyFollowAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Friend.Domain.Model.UserAccessTokenDomain> VerifyFollowAsync(
        #else
        public async Task<Gs2.Gs2Friend.Domain.Model.UserAccessTokenDomain> VerifyFollowAsync(
        #endif
            VerifyFollowRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.VerifyFollowAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = this;
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Friend.Domain.Model.UserAccessTokenDomain> VerifyFriendFuture(
            VerifyFriendRequest request
        ) => VerifyFriendAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Friend.Domain.Model.UserAccessTokenDomain> VerifyFriendAsync(
        #else
        public async Task<Gs2.Gs2Friend.Domain.Model.UserAccessTokenDomain> VerifyFriendAsync(
        #endif
            VerifyFriendRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.VerifyFriendAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = this;
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Friend.Domain.Model.UserAccessTokenDomain> VerifyFriendCountFuture(
            VerifyFriendCountRequest request
        ) => VerifyFriendCountAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Friend.Domain.Model.UserAccessTokenDomain> VerifyFriendCountAsync(
        #else
        public async Task<Gs2.Gs2Friend.Domain.Model.UserAccessTokenDomain> VerifyFriendCountAsync(
        #endif
            VerifyFriendCountRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.VerifyFriendCountAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = this;
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Friend.Domain.Model.SendFriendRequestAccessTokenDomain> SendRequestFuture(
            SendRequestRequest request
        ) => SendRequestAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Friend.Domain.Model.SendFriendRequestAccessTokenDomain> SendRequestAsync(
        #else
        public async Task<Gs2.Gs2Friend.Domain.Model.SendFriendRequestAccessTokenDomain> SendRequestAsync(
        #endif
            SendRequestRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAccessToken(this.AccessToken?.Token);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                this.AccessToken?.TimeOffset,
                () => this._client.SendRequestAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                this.AccessToken?.TimeOffset
            );
            var domain = new Gs2.Gs2Friend.Domain.Model.SendFriendRequestAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                result?.Item?.TargetUserId,
                request.WithProfile
            );

            return domain;
        }

        public Gs2.Gs2Friend.Domain.Model.ProfileAccessTokenDomain Profile(
        ) {
            return new Gs2.Gs2Friend.Domain.Model.ProfileAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken
            );
        }

        public Gs2.Gs2Friend.Domain.Model.PublicProfileAccessTokenDomain PublicProfile(
        ) {
            return new Gs2.Gs2Friend.Domain.Model.PublicProfileAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<string> BlackListUsers(
        )
        {
            return new DescribeBlackListIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<string> BlackListUsersAsync(
        #else
        public DescribeBlackListIterator BlackListUsersAsync(
        #endif
        )
        {
            return new DescribeBlackListIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken
            );
        }

        public Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain BlackList(
        ) {
            return new Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken
            );
        }

        public Gs2.Gs2Friend.Domain.Model.FollowAccessTokenDomain Follow(
            bool? withProfile
        ) {
            return new Gs2.Gs2Friend.Domain.Model.FollowAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                withProfile
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Friend.Model.FriendUser> Friends(
            bool? withProfile = null
        )
        {
            return new DescribeFriendsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken,
                withProfile
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Friend.Model.FriendUser> FriendsAsync(
        #else
        public DescribeFriendsIterator FriendsAsync(
        #endif
            bool? withProfile = null
        )
        {
            return new DescribeFriendsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken,
                withProfile
            );
        }

        public ulong SubscribeFriends(
            Action<Gs2.Gs2Friend.Model.FriendUser[]> callback,
            bool? withProfile = null
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Friend.Model.FriendUser>(
                (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    withProfile,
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
                            callback.Invoke(await FriendsAsync(
                                withProfile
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
        public async UniTask<ulong> SubscribeFriendsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeFriendsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Friend.Model.FriendUser[]> callback,
            bool? withProfile = null
        )
        {
            var items = await FriendsAsync(
                withProfile
            ).ToArrayAsync();
            var callbackId = SubscribeFriends(
                callback,
                withProfile
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeFriends(
            ulong callbackId,
            bool? withProfile = null
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Friend.Model.FriendUser>(
                (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    withProfile,
                    this.AccessToken?.TimeOffset
                ),
                callbackId
            );
        }

        public void InvalidateFriends(
            bool? withProfile = null
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    withProfile,
                    this.AccessToken?.TimeOffset
                )
            );
        }

        public Gs2.Gs2Friend.Domain.Model.FriendAccessTokenDomain Friend(
            bool? withProfile
        ) {
            return new Gs2.Gs2Friend.Domain.Model.FriendAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                withProfile
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Friend.Model.SendFriendRequest> SendRequests(
            bool? withProfile = null
        )
        {
            return new DescribeSendRequestsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken,
                withProfile
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Friend.Model.SendFriendRequest> SendRequestsAsync(
        #else
        public DescribeSendRequestsIterator SendRequestsAsync(
        #endif
            bool? withProfile = null
        )
        {
            return new DescribeSendRequestsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken,
                withProfile
            );
        }

        public ulong SubscribeSendRequests(
            Action<Gs2.Gs2Friend.Model.SendFriendRequest[]> callback,
            bool? withProfile = null
        )
        {
            void ReFetch()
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
                        callback.Invoke(await SendRequestsAsync(
                            withProfile
                        ).ToArrayAsync());
                    }
                    catch (System.Exception) {
                        // ignored
                    }
                }
                Impl().Forget();
            }
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Friend.Model.SendFriendRequest>(
                (null as Gs2.Gs2Friend.Model.SendFriendRequest).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    withProfile,
                    this.AccessToken?.TimeOffset
                ),
                callback,
                ReFetch
            );
        }

        #if GS2_ENABLE_UNITASK
        public async UniTask<ulong> SubscribeSendRequestsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeSendRequestsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Friend.Model.SendFriendRequest[]> callback,
            bool? withProfile = null
        )
        {
            var items = await SendRequestsAsync(
                withProfile
            ).ToArrayAsync();
            var callbackId = SubscribeSendRequests(
                callback,
                withProfile
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeSendRequests(
            ulong callbackId,
            bool? withProfile = null
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Friend.Model.SendFriendRequest>(
                (null as Gs2.Gs2Friend.Model.SendFriendRequest).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    withProfile,
                    this.AccessToken?.TimeOffset
                ),
                callbackId
            );
        }

        public void InvalidateSendRequests(
            bool? withProfile = null
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.SendFriendRequest>(
                (null as Gs2.Gs2Friend.Model.SendFriendRequest).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    withProfile,
                    this.AccessToken?.TimeOffset
                )
            );
        }

        public Gs2.Gs2Friend.Domain.Model.SendFriendRequestAccessTokenDomain SendFriendRequest(
            string targetUserId,
            bool? withProfile = null
        ) {
            return new Gs2.Gs2Friend.Domain.Model.SendFriendRequestAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                targetUserId,
                withProfile
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Friend.Model.ReceiveFriendRequest> ReceiveRequests(
            bool? withProfile = null
        )
        {
            return new DescribeReceiveRequestsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken,
                withProfile
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Friend.Model.ReceiveFriendRequest> ReceiveRequestsAsync(
        #else
        public DescribeReceiveRequestsIterator ReceiveRequestsAsync(
        #endif
            bool? withProfile = null
        )
        {
            return new DescribeReceiveRequestsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AccessToken,
                withProfile
            );
        }

        public ulong SubscribeReceiveRequests(
            Action<Gs2.Gs2Friend.Model.ReceiveFriendRequest[]> callback,
            bool? withProfile = null
        )
        {
            void ReFetch()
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
                        callback.Invoke(await ReceiveRequestsAsync(
                            withProfile
                        ).ToArrayAsync());
                    }
                    catch (System.Exception) {
                        // ignored
                    }
                }
                Impl().Forget();
            }
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Friend.Model.ReceiveFriendRequest>(
                (null as Gs2.Gs2Friend.Model.ReceiveFriendRequest).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    withProfile,
                    this.AccessToken?.TimeOffset
                ),
                callback,
                ReFetch
            );
        }

        #if GS2_ENABLE_UNITASK
        public async UniTask<ulong> SubscribeReceiveRequestsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeReceiveRequestsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Friend.Model.ReceiveFriendRequest[]> callback,
            bool? withProfile = null
        )
        {
            var items = await ReceiveRequestsAsync(
                withProfile
            ).ToArrayAsync();
            var callbackId = SubscribeReceiveRequests(
                callback,
                withProfile
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeReceiveRequests(
            ulong callbackId,
            bool? withProfile = null
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Friend.Model.ReceiveFriendRequest>(
                (null as Gs2.Gs2Friend.Model.ReceiveFriendRequest).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    withProfile,
                    this.AccessToken?.TimeOffset
                ),
                callbackId
            );
        }

        public void InvalidateReceiveRequests(
            bool? withProfile = null
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.ReceiveFriendRequest>(
                (null as Gs2.Gs2Friend.Model.ReceiveFriendRequest).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    withProfile,
                    this.AccessToken?.TimeOffset
                )
            );
        }

        public Gs2.Gs2Friend.Domain.Model.ReceiveFriendRequestAccessTokenDomain ReceiveFriendRequest(
            string fromUserId,
            bool? withProfile = null
        ) {
            return new Gs2.Gs2Friend.Domain.Model.ReceiveFriendRequestAccessTokenDomain(
                this._gs2,
                this.NamespaceName,
                this.AccessToken,
                fromUserId,
                withProfile
            );
        }

    }
}
