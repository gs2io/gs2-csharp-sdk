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
using Gs2.Gs2MegaField.Domain.Iterator;
using Gs2.Gs2MegaField.Model.Cache;
using Gs2.Gs2MegaField.Request;
using Gs2.Gs2MegaField.Result;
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

namespace Gs2.Gs2MegaField.Domain.Model
{

    public partial class AreaModelMasterDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2MegaFieldRestClient _client;
        public string NamespaceName { get; } = null!;
        public string AreaModelName { get; } = null!;
        public string NextPageToken { get; set; } = null!;

        public AreaModelMasterDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            string areaModelName
        ) {
            this._gs2 = gs2;
            this._client = new Gs2MegaFieldRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.AreaModelName = areaModelName;
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2MegaField.Model.LayerModelMaster> LayerModelMasters(
        )
        {
            return new DescribeLayerModelMastersIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AreaModelName
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2MegaField.Model.LayerModelMaster> LayerModelMastersAsync(
        #else
        public DescribeLayerModelMastersIterator LayerModelMastersAsync(
        #endif
        )
        {
            return new DescribeLayerModelMastersIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.AreaModelName
            );
        }

        public ulong SubscribeLayerModelMasters(
            Action<Gs2.Gs2MegaField.Model.LayerModelMaster[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2MegaField.Model.LayerModelMaster>(
                (null as Gs2.Gs2MegaField.Model.LayerModelMaster).CacheParentKey(
                    this.NamespaceName,
                    this.AreaModelName,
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
                            callback.Invoke(await LayerModelMastersAsync(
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
        public async UniTask<ulong> SubscribeLayerModelMastersWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeLayerModelMastersWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2MegaField.Model.LayerModelMaster[]> callback
        )
        {
            var items = await LayerModelMastersAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeLayerModelMasters(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeLayerModelMasters(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2MegaField.Model.LayerModelMaster>(
                (null as Gs2.Gs2MegaField.Model.LayerModelMaster).CacheParentKey(
                    this.NamespaceName,
                    this.AreaModelName,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateLayerModelMasters(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2MegaField.Model.LayerModelMaster>(
                (null as Gs2.Gs2MegaField.Model.LayerModelMaster).CacheParentKey(
                    this.NamespaceName,
                    this.AreaModelName,
                    null
                )
            );
        }

        public Gs2.Gs2MegaField.Domain.Model.LayerModelMasterDomain LayerModelMaster(
            string layerModelName
        ) {
            return new Gs2.Gs2MegaField.Domain.Model.LayerModelMasterDomain(
                this._gs2,
                this.NamespaceName,
                this.AreaModelName,
                layerModelName
            );
        }

    }

    public partial class AreaModelMasterDomain {

        #if UNITY_2017_1_OR_NEWER
        private IFuture<Gs2.Gs2MegaField.Model.AreaModelMaster> GetFuture(
            GetAreaModelMasterRequest request
        ) => GetAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        private async UniTask<Gs2.Gs2MegaField.Model.AreaModelMaster> GetAsync(
        #else
        private async Task<Gs2.Gs2MegaField.Model.AreaModelMaster> GetAsync(
        #endif
            GetAreaModelMasterRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAreaModelName(this.AreaModelName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.GetAreaModelMasterAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            return result?.Item;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2MegaField.Domain.Model.AreaModelMasterDomain> UpdateFuture(
            UpdateAreaModelMasterRequest request
        ) => UpdateAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2MegaField.Domain.Model.AreaModelMasterDomain> UpdateAsync(
        #else
        public async Task<Gs2.Gs2MegaField.Domain.Model.AreaModelMasterDomain> UpdateAsync(
        #endif
            UpdateAreaModelMasterRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAreaModelName(this.AreaModelName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.UpdateAreaModelMasterAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2MegaField.Domain.Model.AreaModelMasterDomain> DeleteFuture(
            DeleteAreaModelMasterRequest request
        ) => DeleteAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2MegaField.Domain.Model.AreaModelMasterDomain> DeleteAsync(
        #else
        public async Task<Gs2.Gs2MegaField.Domain.Model.AreaModelMasterDomain> DeleteAsync(
        #endif
            DeleteAreaModelMasterRequest request
        ) {
            try {
                request = request
                    .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                    .WithNamespaceName(this.NamespaceName)
                    .WithAreaModelName(this.AreaModelName);
                var result = await request.InvokeAsync(
                    _gs2.Cache,
                    null,
                    null,
                    () => this._client.DeleteAreaModelMasterAsync(request)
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
        public IFuture<Gs2.Gs2MegaField.Domain.Model.LayerModelMasterDomain> CreateLayerModelMasterFuture(
            CreateLayerModelMasterRequest request
        ) => CreateLayerModelMasterAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2MegaField.Domain.Model.LayerModelMasterDomain> CreateLayerModelMasterAsync(
        #else
        public async Task<Gs2.Gs2MegaField.Domain.Model.LayerModelMasterDomain> CreateLayerModelMasterAsync(
        #endif
            CreateLayerModelMasterRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithAreaModelName(this.AreaModelName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.CreateLayerModelMasterAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2MegaField.Domain.Model.LayerModelMasterDomain(
                this._gs2,
                this.NamespaceName,
                this.AreaModelName,
                result?.Item?.Name
            );

            return domain;
        }

    }

    public partial class AreaModelMasterDomain {

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2MegaField.Model.AreaModelMaster> ModelFuture() => ModelAsync().ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2MegaField.Model.AreaModelMaster> ModelAsync()
        #else
        public async Task<Gs2.Gs2MegaField.Model.AreaModelMaster> ModelAsync()
        #endif
        {
            // Read without the lock first: a cached value does not need to wait for anyone.
            var (cached, isCached) = (null as Gs2.Gs2MegaField.Model.AreaModelMaster).GetCache(
                this._gs2.Cache,
                this.NamespaceName,
                this.AreaModelName,
                null
            );
            if (isCached) {
                return cached;
            }
            using (await this._gs2.Cache.GetLockObject<Gs2.Gs2MegaField.Model.AreaModelMaster>(
                        (null as Gs2.Gs2MegaField.Model.AreaModelMaster).CacheParentKey(
                            this.NamespaceName,
                            null
                        ),
                        (null as Gs2.Gs2MegaField.Model.AreaModelMaster).CacheKey(
                            this.AreaModelName
                        )
                    ).LockAsync()) {
                var (value, find) = (null as Gs2.Gs2MegaField.Model.AreaModelMaster).GetCache(
                    this._gs2.Cache,
                    this.NamespaceName,
                    this.AreaModelName,
                    null
                );
                if (find) {
                    return value;
                }
                return await (null as Gs2.Gs2MegaField.Model.AreaModelMaster).FetchAsync(
                    this._gs2.Cache,
                    this.NamespaceName,
                    this.AreaModelName,
                    null,
                    () => this.GetAsync(
                        new GetAreaModelMasterRequest()
                    )
                );
            }
        }

        #if UNITY_2017_1_OR_NEWER
            #if GS2_ENABLE_UNITASK
        [Obsolete("The name has been changed to ModelAsync.")]
        public UniTask<Gs2.Gs2MegaField.Model.AreaModelMaster> Model() => ModelAsync();
            #else
        [Obsolete("The name has been changed to ModelFuture.")]
        public IFuture<Gs2.Gs2MegaField.Model.AreaModelMaster> Model() => ModelFuture();
            #endif
        #else
        [Obsolete("The name has been changed to ModelAsync.")]
        public Task<Gs2.Gs2MegaField.Model.AreaModelMaster> Model() => ModelAsync();
        #endif


        public void Invalidate()
        {
            (null as Gs2.Gs2MegaField.Model.AreaModelMaster).DeleteCache(
                this._gs2.Cache,
                this.NamespaceName,
                this.AreaModelName,
                null
            );
        }

        public ulong Subscribe(Action<Gs2.Gs2MegaField.Model.AreaModelMaster> callback)
        {
            return this._gs2.Cache.Subscribe(
                (null as Gs2.Gs2MegaField.Model.AreaModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                (null as Gs2.Gs2MegaField.Model.AreaModelMaster).CacheKey(
                    this.AreaModelName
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
            this._gs2.Cache.Unsubscribe<Gs2.Gs2MegaField.Model.AreaModelMaster>(
                (null as Gs2.Gs2MegaField.Model.AreaModelMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                (null as Gs2.Gs2MegaField.Model.AreaModelMaster).CacheKey(
                    this.AreaModelName
                ),
                callbackId
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Future<ulong> SubscribeWithInitialCallFuture(Action<Gs2.Gs2MegaField.Model.AreaModelMaster> callback) =>
            SubscribeWithInitialCallAsync(callback).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2MegaField.Model.AreaModelMaster> callback)
        #else
        public async Task<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2MegaField.Model.AreaModelMaster> callback)
        #endif
        {
            var item = await ModelAsync();
            var callbackId = Subscribe(callback);
            callback.Invoke(item);
            return callbackId;
        }

    }
}
