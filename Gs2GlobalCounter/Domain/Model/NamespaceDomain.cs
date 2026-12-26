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

    public partial class NamespaceDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2GlobalCounterRestClient _client;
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
            this._client = new Gs2GlobalCounterRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
        }

        public Gs2.Gs2GlobalCounter.Domain.Model.CurrentCounterMasterDomain CurrentCounterMaster(
        ) {
            return new Gs2.Gs2GlobalCounter.Domain.Model.CurrentCounterMasterDomain(
                this._gs2,
                this.NamespaceName
            );
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2GlobalCounter.Model.CounterModel> CounterModels(
        )
        {
            return new DescribeCounterModelsIterator(
                this._gs2,
                this._client,
                this.NamespaceName
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2GlobalCounter.Model.CounterModel> CounterModelsAsync(
        #else
        public DescribeCounterModelsIterator CounterModelsAsync(
        #endif
        )
        {
            return new DescribeCounterModelsIterator(
                this._gs2,
                this._client,
                this.NamespaceName
            );
        }

        public ulong SubscribeCounterModels(
            Action<Gs2.Gs2GlobalCounter.Model.CounterModel[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2GlobalCounter.Model.CounterModel>(
                (null as Gs2.Gs2GlobalCounter.Model.CounterModel).CacheParentKey(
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
                            callback.Invoke(await CounterModelsAsync(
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
        public async UniTask<ulong> SubscribeCounterModelsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeCounterModelsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2GlobalCounter.Model.CounterModel[]> callback
        )
        {
            var items = await CounterModelsAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeCounterModels(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeCounterModels(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2GlobalCounter.Model.CounterModel>(
                (null as Gs2.Gs2GlobalCounter.Model.CounterModel).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateCounterModels(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2GlobalCounter.Model.CounterModel>(
                (null as Gs2.Gs2GlobalCounter.Model.CounterModel).CacheParentKey(
                    this.NamespaceName,
                    null
                )
            );
        }

        public Gs2.Gs2GlobalCounter.Domain.Model.CounterModelDomain CounterModel(
            string counterName
        ) {
            return new Gs2.Gs2GlobalCounter.Domain.Model.CounterModelDomain(
                this._gs2,
                this.NamespaceName,
                counterName
            );
        }

        public Gs2.Gs2GlobalCounter.Domain.Model.CounterDomain Counter(
            string counterName,
            string targetId,
            long? season
        ) {
            return new Gs2.Gs2GlobalCounter.Domain.Model.CounterDomain(
                this._gs2,
                this.NamespaceName,
                counterName,
                targetId,
                season
            );
        }

        public Gs2.Gs2GlobalCounter.Domain.Model.UserDomain User(
            string userId
        ) {
            return new Gs2.Gs2GlobalCounter.Domain.Model.UserDomain(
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
        public Gs2Iterator<Gs2.Gs2GlobalCounter.Model.CounterModelMaster> CounterModelMasters(
            string namePrefix = null
        )
        {
            return new DescribeCounterModelMastersIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                namePrefix
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2GlobalCounter.Model.CounterModelMaster> CounterModelMastersAsync(
        #else
        public DescribeCounterModelMastersIterator CounterModelMastersAsync(
        #endif
            string namePrefix = null
        )
        {
            return new DescribeCounterModelMastersIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                namePrefix
            );
        }

        public ulong SubscribeCounterModelMasters(
            Action<Gs2.Gs2GlobalCounter.Model.CounterModelMaster[]> callback,
            string namePrefix = null
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2GlobalCounter.Model.CounterModelMaster>(
                (null as Gs2.Gs2GlobalCounter.Model.CounterModelMaster).CacheParentKey(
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
                            callback.Invoke(await CounterModelMastersAsync(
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
        public async UniTask<ulong> SubscribeCounterModelMastersWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeCounterModelMastersWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2GlobalCounter.Model.CounterModelMaster[]> callback,
            string namePrefix = null
        )
        {
            var items = await CounterModelMastersAsync(
                namePrefix
            ).ToArrayAsync();
            var callbackId = SubscribeCounterModelMasters(
                callback,
                namePrefix
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeCounterModelMasters(
            ulong callbackId,
            string namePrefix = null
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2GlobalCounter.Model.CounterModelMaster>(
                (null as Gs2.Gs2GlobalCounter.Model.CounterModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateCounterModelMasters(
            string namePrefix = null
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2GlobalCounter.Model.CounterModelMaster>(
                (null as Gs2.Gs2GlobalCounter.Model.CounterModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                )
            );
        }

        public Gs2.Gs2GlobalCounter.Domain.Model.CounterModelMasterDomain CounterModelMaster(
            string counterName
        ) {
            return new Gs2.Gs2GlobalCounter.Domain.Model.CounterModelMasterDomain(
                this._gs2,
                this.NamespaceName,
                counterName
            );
        }

    }

    public partial class NamespaceDomain {

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2GlobalCounter.Domain.Model.NamespaceDomain> GetStatusFuture(
            GetNamespaceStatusRequest request
        ) => GetStatusAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2GlobalCounter.Domain.Model.NamespaceDomain> GetStatusAsync(
        #else
        public async Task<Gs2.Gs2GlobalCounter.Domain.Model.NamespaceDomain> GetStatusAsync(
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
        private IFuture<Gs2.Gs2GlobalCounter.Model.Namespace> GetFuture(
            GetNamespaceRequest request
        ) => GetAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        private async UniTask<Gs2.Gs2GlobalCounter.Model.Namespace> GetAsync(
        #else
        private async Task<Gs2.Gs2GlobalCounter.Model.Namespace> GetAsync(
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
        public IFuture<Gs2.Gs2GlobalCounter.Domain.Model.NamespaceDomain> UpdateFuture(
            UpdateNamespaceRequest request
        ) => UpdateAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2GlobalCounter.Domain.Model.NamespaceDomain> UpdateAsync(
        #else
        public async Task<Gs2.Gs2GlobalCounter.Domain.Model.NamespaceDomain> UpdateAsync(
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
        public IFuture<Gs2.Gs2GlobalCounter.Domain.Model.NamespaceDomain> DeleteFuture(
            DeleteNamespaceRequest request
        ) => DeleteAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2GlobalCounter.Domain.Model.NamespaceDomain> DeleteAsync(
        #else
        public async Task<Gs2.Gs2GlobalCounter.Domain.Model.NamespaceDomain> DeleteAsync(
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
        public IFuture<Gs2.Gs2GlobalCounter.Domain.Model.CounterDomain[]> GetCountersFuture(
            GetCountersRequest request
        ) => GetCountersAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2GlobalCounter.Domain.Model.CounterDomain[]> GetCountersAsync(
        #else
        public async Task<Gs2.Gs2GlobalCounter.Domain.Model.CounterDomain[]> GetCountersAsync(
        #endif
            GetCountersRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.GetCountersAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = result?.Items?.Select(v => new Gs2.Gs2GlobalCounter.Domain.Model.CounterDomain(
                this._gs2,
                this.NamespaceName,
                v?.CounterName,
                v?.TargetId,
                v?.Season
            )).ToArray() ?? Array.Empty<Gs2.Gs2GlobalCounter.Domain.Model.CounterDomain>();
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2GlobalCounter.Domain.Model.CounterDomain> VerifyCounterValueFuture(
            VerifyCounterValueByUserIdRequest request
        ) => VerifyCounterValueAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2GlobalCounter.Domain.Model.CounterDomain> VerifyCounterValueAsync(
        #else
        public async Task<Gs2.Gs2GlobalCounter.Domain.Model.CounterDomain> VerifyCounterValueAsync(
        #endif
            VerifyCounterValueByUserIdRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
/* diff --- start
                .WithNamespaceName(this.NamespaceName)
                .WithUserId(this.UserId);
 diff --- end */
/* diff +++ start */
                .WithNamespaceName(this.NamespaceName);
/* diff +++ end */
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.VerifyCounterValueByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2GlobalCounter.Domain.Model.CounterDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.CounterName,
                result?.Item?.TargetId,
                result?.Item?.Season
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2GlobalCounter.Domain.Model.CounterModelMasterDomain> CreateCounterModelMasterFuture(
            CreateCounterModelMasterRequest request
        ) => CreateCounterModelMasterAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2GlobalCounter.Domain.Model.CounterModelMasterDomain> CreateCounterModelMasterAsync(
        #else
        public async Task<Gs2.Gs2GlobalCounter.Domain.Model.CounterModelMasterDomain> CreateCounterModelMasterAsync(
        #endif
            CreateCounterModelMasterRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.CreateCounterModelMasterAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2GlobalCounter.Domain.Model.CounterModelMasterDomain(
                this._gs2,
                this.NamespaceName,
                result?.Item?.Name
            );

            return domain;
        }

    }

    public partial class NamespaceDomain {

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2GlobalCounter.Model.Namespace> ModelFuture() => ModelAsync().ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2GlobalCounter.Model.Namespace> ModelAsync()
        #else
        public async Task<Gs2.Gs2GlobalCounter.Model.Namespace> ModelAsync()
        #endif
        {
            // Read without the lock first: a cached value does not need to wait for anyone.
            var (cached, isCached) = (null as Gs2.Gs2GlobalCounter.Model.Namespace).GetCache(
                this._gs2.Cache,
                this.NamespaceName,
                null
            );
            if (isCached) {
                return cached;
            }
            using (await this._gs2.Cache.GetLockObject<Gs2.Gs2GlobalCounter.Model.Namespace>(
                        (null as Gs2.Gs2GlobalCounter.Model.Namespace).CacheParentKey(
                            null
                        ),
                        (null as Gs2.Gs2GlobalCounter.Model.Namespace).CacheKey(
                            this.NamespaceName
                        )
                    ).LockAsync()) {
                var (value, find) = (null as Gs2.Gs2GlobalCounter.Model.Namespace).GetCache(
                    this._gs2.Cache,
                    this.NamespaceName,
                    null
                );
                if (find) {
                    return value;
                }
                return await (null as Gs2.Gs2GlobalCounter.Model.Namespace).FetchAsync(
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
        public UniTask<Gs2.Gs2GlobalCounter.Model.Namespace> Model() => ModelAsync();
            #else
        [Obsolete("The name has been changed to ModelFuture.")]
        public IFuture<Gs2.Gs2GlobalCounter.Model.Namespace> Model() => ModelFuture();
            #endif
        #else
        [Obsolete("The name has been changed to ModelAsync.")]
        public Task<Gs2.Gs2GlobalCounter.Model.Namespace> Model() => ModelAsync();
        #endif


        public void Invalidate()
        {
            (null as Gs2.Gs2GlobalCounter.Model.Namespace).DeleteCache(
                this._gs2.Cache,
                this.NamespaceName,
                null
            );
        }

        public ulong Subscribe(Action<Gs2.Gs2GlobalCounter.Model.Namespace> callback)
        {
            return this._gs2.Cache.Subscribe(
                (null as Gs2.Gs2GlobalCounter.Model.Namespace).CacheParentKey(
                    null
                ),
                (null as Gs2.Gs2GlobalCounter.Model.Namespace).CacheKey(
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
            this._gs2.Cache.Unsubscribe<Gs2.Gs2GlobalCounter.Model.Namespace>(
                (null as Gs2.Gs2GlobalCounter.Model.Namespace).CacheParentKey(
                    null
                ),
                (null as Gs2.Gs2GlobalCounter.Model.Namespace).CacheKey(
                    this.NamespaceName
                ),
                callbackId
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Future<ulong> SubscribeWithInitialCallFuture(Action<Gs2.Gs2GlobalCounter.Model.Namespace> callback) =>
            SubscribeWithInitialCallAsync(callback).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2GlobalCounter.Model.Namespace> callback)
        #else
        public async Task<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2GlobalCounter.Model.Namespace> callback)
        #endif
        {
            var item = await ModelAsync();
            var callbackId = Subscribe(callback);
            callback.Invoke(item);
            return callbackId;
        }

    }
}
