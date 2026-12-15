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

    public partial class UserDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2ChatRestClient _client;
        public string NamespaceName { get; } = null!;
        public string UserId { get; } = null!;
        public string NextPageToken { get; set; } = null!;

        public UserDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            string userId
        ) {
            this._gs2 = gs2;
            this._client = new Gs2ChatRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.UserId = userId;
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Chat.Model.Room> Rooms(
            string namePrefix = null
        )
        {
            return new DescribeRoomsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                namePrefix
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Chat.Model.Room> RoomsAsync(
        #else
        public DescribeRoomsIterator RoomsAsync(
        #endif
            string namePrefix = null
        )
        {
            return new DescribeRoomsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                namePrefix
            );
        }

        public ulong SubscribeRooms(
            Action<Gs2.Gs2Chat.Model.Room[]> callback,
            string namePrefix = null
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Chat.Model.Room>(
                (null as Gs2.Gs2Chat.Model.Room).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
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
                            callback.Invoke(await RoomsAsync(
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
        public async UniTask<ulong> SubscribeRoomsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeRoomsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Chat.Model.Room[]> callback,
            string namePrefix = null
        )
        {
            var items = await RoomsAsync(
                namePrefix
            ).ToArrayAsync();
            var callbackId = SubscribeRooms(
                callback,
                namePrefix
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeRooms(
            ulong callbackId,
            string namePrefix = null
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Chat.Model.Room>(
                (null as Gs2.Gs2Chat.Model.Room).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateRooms(
            string namePrefix = null
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Chat.Model.Room>(
                (null as Gs2.Gs2Chat.Model.Room).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                )
            );
        }

        public Gs2.Gs2Chat.Domain.Model.RoomDomain Room(
            string roomName,
            string password = null
        ) {
            return new Gs2.Gs2Chat.Domain.Model.RoomDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
                roomName,
                password
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Chat.Model.Subscribe> Subscribes(
            string roomNamePrefix = null,
            string timeOffsetToken = null
        )
        {
            return new DescribeSubscribesByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                roomNamePrefix,
                timeOffsetToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Chat.Model.Subscribe> SubscribesAsync(
        #else
        public DescribeSubscribesByUserIdIterator SubscribesAsync(
        #endif
            string roomNamePrefix = null,
            string timeOffsetToken = null
        )
        {
            return new DescribeSubscribesByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                roomNamePrefix,
                timeOffsetToken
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
                    null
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
                    null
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
                    null
                )
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Chat.Model.Subscribe> SubscribesByRoomName(
            string roomName
        )
        {
            return new DescribeSubscribesByRoomNameIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                roomName
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Chat.Model.Subscribe> SubscribesByRoomNameAsync(
        #else
        public DescribeSubscribesByRoomNameIterator SubscribesByRoomNameAsync(
        #endif
            string roomName
        )
        {
            return new DescribeSubscribesByRoomNameIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                roomName
            );
        }

        public ulong SubscribeSubscribesByRoomName(
            Action<Gs2.Gs2Chat.Model.Subscribe[]> callback,
            string roomName
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Chat.Model.Subscribe>(
                (null as Gs2.Gs2Chat.Model.Subscribe).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                ),
                items => callback.Invoke(items
                    .Where(item => roomName == null || item.RoomName == roomName)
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
                            callback.Invoke(await SubscribesByRoomNameAsync(
                                roomName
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
        public async UniTask<ulong> SubscribeSubscribesByRoomNameWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeSubscribesByRoomNameWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2Chat.Model.Subscribe[]> callback,
            string roomName
        )
        {
            var items = await SubscribesByRoomNameAsync(
                roomName
            ).ToArrayAsync();
            var callbackId = SubscribeSubscribesByRoomName(
                callback,
                roomName
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeSubscribesByRoomName(
            ulong callbackId,
            string roomName
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Chat.Model.Subscribe>(
                (null as Gs2.Gs2Chat.Model.Subscribe).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateSubscribesByRoomName(
            string roomName
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Chat.Model.Subscribe>(
                (null as Gs2.Gs2Chat.Model.Subscribe).CacheParentKey(
                    this.NamespaceName,
                    this.UserId,
                    null
                )
            );
        }

        public Gs2.Gs2Chat.Domain.Model.SubscribeDomain Subscribe(
            string roomName
        ) {
            return new Gs2.Gs2Chat.Domain.Model.SubscribeDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
                roomName
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Chat.Model.PostBan> PostBans(
            string timeOffsetToken = null
        )
        {
            return new DescribePostBansByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                timeOffsetToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Chat.Model.PostBan> PostBansAsync(
        #else
        public DescribePostBansByUserIdIterator PostBansAsync(
        #endif
            string timeOffsetToken = null
        )
        {
            return new DescribePostBansByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                timeOffsetToken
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
                    null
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
                    null
                )
            );
        }

        public Gs2.Gs2Chat.Domain.Model.PostBanDomain PostBan(
            string postBanName
        ) {
            return new Gs2.Gs2Chat.Domain.Model.PostBanDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
                postBanName
            );
        }

    }

    public partial class UserDomain {

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Chat.Domain.Model.PostBanDomain> AddPostBanFuture(
            AddPostBanByUserIdRequest request
        ) => AddPostBanAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Chat.Domain.Model.PostBanDomain> AddPostBanAsync(
        #else
        public async Task<Gs2.Gs2Chat.Domain.Model.PostBanDomain> AddPostBanAsync(
        #endif
            AddPostBanByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.AddPostBanByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2Chat.Domain.Model.PostBanDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.UserId,
                result?.Item?.Name
            );

            return domain;
        }

    }

    public partial class UserDomain {

    }
}
