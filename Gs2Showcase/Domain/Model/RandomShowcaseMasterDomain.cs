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
using Gs2.Gs2Showcase.Domain.Iterator;
using Gs2.Gs2Showcase.Model.Cache;
using Gs2.Gs2Showcase.Request;
using Gs2.Gs2Showcase.Result;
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

namespace Gs2.Gs2Showcase.Domain.Model
{

    public partial class RandomShowcaseMasterDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2ShowcaseRestClient _client;
        public string NamespaceName { get; } = null!;
        public string ShowcaseName { get; } = null!;

        public RandomShowcaseMasterDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            string showcaseName
        ) {
            this._gs2 = gs2;
            this._client = new Gs2ShowcaseRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.ShowcaseName = showcaseName;
        }

    }

    public partial class RandomShowcaseMasterDomain {

        #if UNITY_2017_1_OR_NEWER
        private IFuture<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> GetFuture(
            GetRandomShowcaseMasterRequest request
        ) => GetAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        private async UniTask<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> GetAsync(
        #else
        private async Task<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> GetAsync(
        #endif
            GetRandomShowcaseMasterRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithShowcaseName(this.ShowcaseName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.GetRandomShowcaseMasterAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            return result?.Item;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Showcase.Domain.Model.RandomShowcaseMasterDomain> UpdateFuture(
            UpdateRandomShowcaseMasterRequest request
        ) => UpdateAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Showcase.Domain.Model.RandomShowcaseMasterDomain> UpdateAsync(
        #else
        public async Task<Gs2.Gs2Showcase.Domain.Model.RandomShowcaseMasterDomain> UpdateAsync(
        #endif
            UpdateRandomShowcaseMasterRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithShowcaseName(this.ShowcaseName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.UpdateRandomShowcaseMasterAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Showcase.Domain.Model.RandomShowcaseMasterDomain> DeleteFuture(
            DeleteRandomShowcaseMasterRequest request
        ) => DeleteAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Showcase.Domain.Model.RandomShowcaseMasterDomain> DeleteAsync(
        #else
        public async Task<Gs2.Gs2Showcase.Domain.Model.RandomShowcaseMasterDomain> DeleteAsync(
        #endif
            DeleteRandomShowcaseMasterRequest request
        ) {
            try {
                request = request
                    .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                    .WithNamespaceName(this.NamespaceName)
                    .WithShowcaseName(this.ShowcaseName);
                var result = await request.InvokeAsync(
                    _gs2.Cache,
                    null,
                    null,
                    () => this._client.DeleteRandomShowcaseMasterAsync(request)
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

    }

    public partial class RandomShowcaseMasterDomain {

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> ModelFuture() => ModelAsync().ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> ModelAsync()
        #else
        public async Task<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> ModelAsync()
        #endif
        {
            // Read without the lock first: a cached value does not need to wait for anyone.
            var (cached, isCached) = (null as Gs2.Gs2Showcase.Model.RandomShowcaseMaster).GetCache(
                this._gs2.Cache,
                this.NamespaceName,
                this.ShowcaseName,
                null
            );
            if (isCached) {
                return cached;
            }
            using (await this._gs2.Cache.GetLockObject<Gs2.Gs2Showcase.Model.RandomShowcaseMaster>(
                        (null as Gs2.Gs2Showcase.Model.RandomShowcaseMaster).CacheParentKey(
                            this.NamespaceName,
                            null
                        ),
                        (null as Gs2.Gs2Showcase.Model.RandomShowcaseMaster).CacheKey(
                            this.ShowcaseName
                        )
                    ).LockAsync()) {
                var (value, find) = (null as Gs2.Gs2Showcase.Model.RandomShowcaseMaster).GetCache(
                    this._gs2.Cache,
                    this.NamespaceName,
                    this.ShowcaseName,
                    null
                );
                if (find) {
                    return value;
                }
                return await (null as Gs2.Gs2Showcase.Model.RandomShowcaseMaster).FetchAsync(
                    this._gs2.Cache,
                    this.NamespaceName,
                    this.ShowcaseName,
                    null,
                    () => this.GetAsync(
                        new GetRandomShowcaseMasterRequest()
                    )
                );
            }
        }

        #if UNITY_2017_1_OR_NEWER
            #if GS2_ENABLE_UNITASK
        [Obsolete("The name has been changed to ModelAsync.")]
        public UniTask<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> Model() => ModelAsync();
            #else
        [Obsolete("The name has been changed to ModelFuture.")]
        public IFuture<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> Model() => ModelFuture();
            #endif
        #else
        [Obsolete("The name has been changed to ModelAsync.")]
        public Task<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> Model() => ModelAsync();
        #endif


        public void Invalidate()
        {
            (null as Gs2.Gs2Showcase.Model.RandomShowcaseMaster).DeleteCache(
                this._gs2.Cache,
                this.NamespaceName,
                this.ShowcaseName,
                null
            );
        }

        public ulong Subscribe(Action<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> callback)
        {
            return this._gs2.Cache.Subscribe(
                (null as Gs2.Gs2Showcase.Model.RandomShowcaseMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                (null as Gs2.Gs2Showcase.Model.RandomShowcaseMaster).CacheKey(
                    this.ShowcaseName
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
            this._gs2.Cache.Unsubscribe<Gs2.Gs2Showcase.Model.RandomShowcaseMaster>(
                (null as Gs2.Gs2Showcase.Model.RandomShowcaseMaster).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                (null as Gs2.Gs2Showcase.Model.RandomShowcaseMaster).CacheKey(
                    this.ShowcaseName
                ),
                callbackId
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Future<ulong> SubscribeWithInitialCallFuture(Action<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> callback) =>
            SubscribeWithInitialCallAsync(callback).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> callback)
        #else
        public async Task<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2Showcase.Model.RandomShowcaseMaster> callback)
        #endif
        {
            var item = await ModelAsync();
            var callbackId = Subscribe(callback);
            callback.Invoke(item);
            return callbackId;
        }

    }
}
