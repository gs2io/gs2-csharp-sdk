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
using System.Collections;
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

    public partial class AccountDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2AccountRestClient _client;
        public string NamespaceName { get; } = null!;
        public string UserId { get; } = null!;
        public Gs2.Gs2Account.Model.BanStatus[] BanStatuses { get; set; } = null!;
        public string Body { get; set; } = null!;
        public string Signature { get; set; } = null!;
        public string Token { get; set; } = null!;
        public long? Expire { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string AuthorizationUrl { get; set; } = null!;
        public string NextPageToken { get; set; } = null!;

        public AccountDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            string userId
        ) {
            this._gs2 = gs2;
            this._client = new Gs2AccountRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.UserId = userId;
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Account.Model.TakeOver> TakeOvers(
            string timeOffsetToken = null
        )
        {
            return new DescribeTakeOversByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                timeOffsetToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Account.Model.TakeOver> TakeOversAsync(
        #else
        public DescribeTakeOversByUserIdIterator TakeOversAsync(
        #endif
            string timeOffsetToken = null
        )
        {
            return new DescribeTakeOversByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                timeOffsetToken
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
/* diff --- start
                            callback.Invoke(await TakeOversAsync(
                            ).ToArrayAsync());
 diff --- end */
                            callback.Invoke(await TakeOversAsync().ToArrayAsync()); /* diff +++ */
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
                    null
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
                    null
                )
            );
        }

        public Gs2.Gs2Account.Domain.Model.TakeOverDomain TakeOver(
            int? type
        ) {
            return new Gs2.Gs2Account.Domain.Model.TakeOverDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
                type
            );
        }

        public Gs2.Gs2Account.Domain.Model.DataOwnerDomain DataOwner(
        ) {
            return new Gs2.Gs2Account.Domain.Model.DataOwnerDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Account.Model.PlatformId> PlatformIds(
            string timeOffsetToken = null
        )
        {
            return new DescribePlatformIdsByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                timeOffsetToken
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Account.Model.PlatformId> PlatformIdsAsync(
        #else
        public DescribePlatformIdsByUserIdIterator PlatformIdsAsync(
        #endif
            string timeOffsetToken = null
        )
        {
            return new DescribePlatformIdsByUserIdIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.UserId,
                timeOffsetToken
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
/* diff --- start
                            callback.Invoke(await PlatformIdsAsync(
                            ).ToArrayAsync());
 diff --- end */
                            callback.Invoke(await PlatformIdsAsync().ToArrayAsync()); /* diff +++ */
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
                    null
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
                    null
                )
            );
        }

        public Gs2.Gs2Account.Domain.Model.PlatformIdDomain PlatformId(
            int? type
        ) {
            return new Gs2.Gs2Account.Domain.Model.PlatformIdDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
/* diff --- start
                type,
                userIdentifier
 diff --- end */
                type /* diff +++ */
            );
        }

    }

    public partial class AccountDomain {

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountDomain> UpdateTimeOffsetFuture(
            UpdateTimeOffsetRequest request
        ) => UpdateTimeOffsetAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountDomain> UpdateTimeOffsetAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountDomain> UpdateTimeOffsetAsync(
        #endif
            UpdateTimeOffsetRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.UpdateTimeOffsetAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountDomain> UpdateBannedFuture(
            UpdateBannedRequest request
        ) => UpdateBannedAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountDomain> UpdateBannedAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountDomain> UpdateBannedAsync(
        #endif
            UpdateBannedRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.UpdateBannedAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountDomain> AddBanFuture(
            AddBanRequest request
        ) => AddBanAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountDomain> AddBanAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountDomain> AddBanAsync(
        #endif
            AddBanRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.AddBanAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountDomain> RemoveBanFuture(
            RemoveBanRequest request
        ) => RemoveBanAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountDomain> RemoveBanAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountDomain> RemoveBanAsync(
        #endif
            RemoveBanRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.RemoveBanAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        private IFuture<Gs2.Gs2Account.Model.Account> GetFuture(
            GetAccountRequest request
        ) => GetAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        private async UniTask<Gs2.Gs2Account.Model.Account> GetAsync(
        #else
        private async Task<Gs2.Gs2Account.Model.Account> GetAsync(
        #endif
            GetAccountRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.GetAccountAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            return result?.Item;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountDomain> DeleteFuture(
            DeleteAccountRequest request
        ) => DeleteAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountDomain> DeleteAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountDomain> DeleteAsync(
        #endif
            DeleteAccountRequest request
        ) {
            try {
                request = request
                    .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                    .WithNamespaceName(this.NamespaceName)
                    .WithUserId(this.UserId);
                var result = await request.InvokeAsync(
                    _gs2.Cache,
                    this.UserId,
                    null,
                    () => this._client.DeleteAccountAsync(request)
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
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountDomain> AuthenticationFuture(
            AuthenticationRequest request
        ) => AuthenticationAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountDomain> AuthenticationAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountDomain> AuthenticationAsync(
        #endif
            AuthenticationRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.AuthenticationAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;
            domain.BanStatuses = result?.BanStatuses;
            domain.Body = result?.Body;
            domain.Signature = result?.Signature;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountDomain> RequestDeletionFuture(
            RequestDeletionByUserIdRequest request
        ) => RequestDeletionAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountDomain> RequestDeletionAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountDomain> RequestDeletionAsync(
        #endif
            RequestDeletionByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.RequestDeletionByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountDomain> CancelDeletionFuture(
            CancelDeletionRequest request
        ) => CancelDeletionAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountDomain> CancelDeletionAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountDomain> CancelDeletionAsync(
        #endif
            CancelDeletionRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.CancelDeletionAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountDomain> CancelDeletionFuture(
            CancelDeletionByUserIdRequest request
        ) => CancelDeletionAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountDomain> CancelDeletionAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountDomain> CancelDeletionAsync(
        #endif
            CancelDeletionByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.CancelDeletionByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountDomain> ExecuteDeletionFuture(
            ExecuteDeletionByUserIdRequest request
        ) => ExecuteDeletionAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountDomain> ExecuteDeletionAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountDomain> ExecuteDeletionAsync(
        #endif
            ExecuteDeletionByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.ExecuteDeletionByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.TakeOverDomain> IssueTakeOverCodeFuture(
            IssueTakeOverCodeByUserIdRequest request
        ) => IssueTakeOverCodeAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.TakeOverDomain> IssueTakeOverCodeAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.TakeOverDomain> IssueTakeOverCodeAsync(
        #endif
            IssueTakeOverCodeByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.IssueTakeOverCodeByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2Account.Domain.Model.TakeOverDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.UserId,
                result?.Item?.Type
            );
            domain.Password = result?.Password;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.TakeOverDomain> CreateTakeOverOpenIdConnectAndFuture(
            CreateTakeOverOpenIdConnectAndByUserIdRequest request
        ) => CreateTakeOverOpenIdConnectAndAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.TakeOverDomain> CreateTakeOverOpenIdConnectAndAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.TakeOverDomain> CreateTakeOverOpenIdConnectAndAsync(
        #endif
            CreateTakeOverOpenIdConnectAndByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.CreateTakeOverOpenIdConnectAndByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2Account.Domain.Model.TakeOverDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.UserId,
                result?.Item?.Type
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.TakeOverDomain> UpdateTakeOverOpenIdConnectFuture(
            UpdateTakeOverOpenIdConnectByUserIdRequest request
        ) => UpdateTakeOverOpenIdConnectAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.TakeOverDomain> UpdateTakeOverOpenIdConnectAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.TakeOverDomain> UpdateTakeOverOpenIdConnectAsync(
        #endif
            UpdateTakeOverOpenIdConnectByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.UpdateTakeOverOpenIdConnectByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2Account.Domain.Model.TakeOverDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.UserId,
                result?.Item?.Type
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.TakeOverDomain> DeleteTakeOverByUserIdentifierFuture(
            DeleteTakeOverByUserIdentifierRequest request
        ) => DeleteTakeOverByUserIdentifierAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.TakeOverDomain> DeleteTakeOverByUserIdentifierAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.TakeOverDomain> DeleteTakeOverByUserIdentifierAsync(
        #endif
            DeleteTakeOverByUserIdentifierRequest request
        ) {
            try {
                request = request
                    .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
/* diff --- start
                    .WithNamespaceName(this.NamespaceName)
                    .WithUserId(this.UserId);
 diff --- end */
                    .WithNamespaceName(this.NamespaceName); /* diff +++ */
                var result = await request.InvokeAsync(
                    _gs2.Cache,
                    this.UserId,
                    null,
                    () => this._client.DeleteTakeOverByUserIdentifierAsync(request)
                );
                _gs2.UpdateCacheFromScriptTransactionResults(
                    result?.Metadata,
                    null
                );
/* diff +++ start */
                var domain = new Gs2.Gs2Account.Domain.Model.TakeOverDomain(
                    this._gs2,
                    this.NamespaceName,
                    result?.Item?.UserId,
                    result?.Item?.Type
                );
                return domain;
/* diff +++ end */
            }
/* diff --- start
            catch (NotFoundException e) {}
            var domain = new Gs2.Gs2Account.Domain.Model.TakeOverDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.UserId,
                result?.Item?.Type
            );
            return domain;
 diff --- end */
/* diff +++ start */
            catch (NotFoundException e) {
                return null;
            }
/* diff +++ end */
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.TakeOverDomain> DeleteTakeOverFuture(
            DeleteTakeOverByUserIdRequest request
        ) => DeleteTakeOverAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.TakeOverDomain> DeleteTakeOverAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.TakeOverDomain> DeleteTakeOverAsync(
        #endif
            DeleteTakeOverByUserIdRequest request
        ) {
            try {
                request = request
                    .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                    .WithNamespaceName(this.NamespaceName)
                    .WithUserId(this.UserId);
                var result = await request.InvokeAsync(
                    _gs2.Cache,
                    this.UserId,
                    null,
                    () => this._client.DeleteTakeOverByUserIdAsync(request)
                );
                _gs2.UpdateCacheFromScriptTransactionResults(
                    result?.Metadata,
                    null
                );
/* diff +++ start */
                var domain = new Gs2.Gs2Account.Domain.Model.TakeOverDomain(
                    this._gs2,
                    this.NamespaceName,
                    result?.Item?.UserId,
                    result?.Item?.Type
                );
                return domain;
/* diff +++ end */
            }
/* diff --- start
            catch (NotFoundException e) {}
            var domain = new Gs2.Gs2Account.Domain.Model.TakeOverDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.UserId,
                result?.Item?.Type
            );
            return domain;
        }

        //#if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.AccountDomain> GetAuthorizationUrlFuture(
            GetAuthorizationUrlRequest request
        ) => GetAuthorizationUrlAsync(request).ToGs2Future();
        //#endif

        //#if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.AccountDomain> GetAuthorizationUrlAsync(
        //#else
        public async Task<Gs2.Gs2Account.Domain.Model.AccountDomain> GetAuthorizationUrlAsync(
        //#endif
            GetAuthorizationUrlRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.GetAuthorizationUrlAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;
            this.AuthorizationUrl = domain.AuthorizationUrl = result?.AuthorizationUrl;
            return domain;
 diff --- end */
/* diff +++ start */
            catch (NotFoundException e) {
                return null;
            }
/* diff +++ end */
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.DataOwnerDomain> DeleteDataOwnerFuture(
            DeleteDataOwnerByUserIdRequest request
        ) => DeleteDataOwnerAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.DataOwnerDomain> DeleteDataOwnerAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.DataOwnerDomain> DeleteDataOwnerAsync(
        #endif
            DeleteDataOwnerByUserIdRequest request
        ) {
            try {
                request = request
                    .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                    .WithNamespaceName(this.NamespaceName)
                    .WithUserId(this.UserId);
                var result = await request.InvokeAsync(
                    _gs2.Cache,
                    this.UserId,
                    null,
                    () => this._client.DeleteDataOwnerByUserIdAsync(request)
                );
                _gs2.UpdateCacheFromScriptTransactionResults(
                    result?.Metadata,
                    null
                );
/* diff +++ start */
                var domain = new Gs2.Gs2Account.Domain.Model.DataOwnerDomain(
                    this._gs2,
                    this.NamespaceName,
                    result?.Item?.UserId
                );
                return domain;
/* diff +++ end */
            }
/* diff --- start
            catch (NotFoundException e) {}
            var domain = new Gs2.Gs2Account.Domain.Model.DataOwnerDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.UserId
            );
            return domain;
 diff --- end */
/* diff +++ start */
            catch (NotFoundException e) {
                return null;
            }
/* diff +++ end */
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Account.Domain.Model.PlatformIdDomain> DeletePlatformIdFuture(
            DeletePlatformIdByUserIdRequest request
        ) => DeletePlatformIdAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Account.Domain.Model.PlatformIdDomain> DeletePlatformIdAsync(
        #else
        public async Task<Gs2.Gs2Account.Domain.Model.PlatformIdDomain> DeletePlatformIdAsync(
        #endif
            DeletePlatformIdByUserIdRequest request
        ) {
            try {
                request = request
                    .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                    .WithNamespaceName(this.NamespaceName)
                    .WithUserId(this.UserId);
                var result = await request.InvokeAsync(
                    _gs2.Cache,
                    this.UserId,
                    null,
                    () => this._client.DeletePlatformIdByUserIdAsync(request)
                );
                _gs2.UpdateCacheFromScriptTransactionResults(
                    result?.Metadata,
                    null
                );
/* diff +++ start */
                var domain = new Gs2.Gs2Account.Domain.Model.PlatformIdDomain(
                    this._gs2,
                    this.NamespaceName,
                    result?.Item?.UserId,
                    result?.Item?.Type
                );
                return domain;
/* diff +++ end */
            }
/* diff --- start
            catch (NotFoundException e) {}
            var domain = new Gs2.Gs2Account.Domain.Model.PlatformIdDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.UserId,
                result?.Item?.Type,
                result?.Item?.UserIdentifier
            );
            return domain;
 diff --- end */
/* diff +++ start */
            catch (NotFoundException e) {
                return null;
            }
/* diff +++ end */
        }

    }

    public partial class AccountDomain {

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
                null
            );
            if (isCached) {
                return cached;
            }
            using (await this._gs2.Cache.GetLockObject<Gs2.Gs2Account.Model.Account>(
                        (null as Gs2.Gs2Account.Model.Account).CacheParentKey(
                            this.NamespaceName,
                            null
                        ),
                        (null as Gs2.Gs2Account.Model.Account).CacheKey(
                            this.UserId
                        )
                    ).LockAsync()) {
                var (value, find) = (null as Gs2.Gs2Account.Model.Account).GetCache(
                    this._gs2.Cache,
                    this.NamespaceName,
                    this.UserId,
                    null
                );
                if (find) {
                    return value;
                }
                return await (null as Gs2.Gs2Account.Model.Account).FetchAsync(
                    this._gs2.Cache,
                    this.NamespaceName,
                    this.UserId,
                    null,
                    () => this.GetAsync(
                        new GetAccountRequest()
                    )
                );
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
                null
            );
        }

        public ulong Subscribe(Action<Gs2.Gs2Account.Model.Account> callback)
        {
            return this._gs2.Cache.Subscribe(
                (null as Gs2.Gs2Account.Model.Account).CacheParentKey(
                    this.NamespaceName,
                    null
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
/* diff +++ start */
        #if GS2_ENABLE_UNITASK
                            await UniTask.SwitchToMainThread();
        #endif
/* diff +++ end */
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
                    null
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
