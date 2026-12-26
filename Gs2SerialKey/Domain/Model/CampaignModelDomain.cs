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
using Gs2.Gs2SerialKey.Domain.Iterator;
using Gs2.Gs2SerialKey.Model.Cache;
using Gs2.Gs2SerialKey.Request;
using Gs2.Gs2SerialKey.Result;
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

namespace Gs2.Gs2SerialKey.Domain.Model
{

    public partial class CampaignModelDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2SerialKeyRestClient _client;
        public string NamespaceName { get; } = null!;
        public string CampaignModelName { get; } = null!;
        public string NextPageToken { get; set; } = null!;

        public CampaignModelDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            string campaignModelName
        ) {
            this._gs2 = gs2;
            this._client = new Gs2SerialKeyRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.CampaignModelName = campaignModelName;
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2SerialKey.Model.IssueJob> IssueJobs(
        )
        {
            return new DescribeIssueJobsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.CampaignModelName
            );
        }
        #endif

        #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2SerialKey.Model.IssueJob> IssueJobsAsync(
        #else
        public DescribeIssueJobsIterator IssueJobsAsync(
        #endif
        )
        {
            return new DescribeIssueJobsIterator(
                this._gs2,
                this._client,
                this.NamespaceName,
                this.CampaignModelName
            );
        }

        public ulong SubscribeIssueJobs(
            Action<Gs2.Gs2SerialKey.Model.IssueJob[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2SerialKey.Model.IssueJob>(
                (null as Gs2.Gs2SerialKey.Model.IssueJob).CacheParentKey(
                    this.NamespaceName,
                    this.CampaignModelName,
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
                            callback.Invoke(await IssueJobsAsync(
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
        public async UniTask<ulong> SubscribeIssueJobsWithInitialCallAsync(
        #else
        public async Task<ulong> SubscribeIssueJobsWithInitialCallAsync(
        #endif
            Action<Gs2.Gs2SerialKey.Model.IssueJob[]> callback
        )
        {
            var items = await IssueJobsAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeIssueJobs(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }

        public void UnsubscribeIssueJobs(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2SerialKey.Model.IssueJob>(
                (null as Gs2.Gs2SerialKey.Model.IssueJob).CacheParentKey(
                    this.NamespaceName,
                    this.CampaignModelName,
                    null
                ),
                callbackId
            );
        }

        public void InvalidateIssueJobs(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2SerialKey.Model.IssueJob>(
                (null as Gs2.Gs2SerialKey.Model.IssueJob).CacheParentKey(
                    this.NamespaceName,
                    this.CampaignModelName,
                    null
                )
            );
        }

        public Gs2.Gs2SerialKey.Domain.Model.IssueJobDomain IssueJob(
            string issueJobName
        ) {
            return new Gs2.Gs2SerialKey.Domain.Model.IssueJobDomain(
                this._gs2,
                this.NamespaceName,
                this.CampaignModelName,
                issueJobName
            );
        }

    }

    public partial class CampaignModelDomain {

        #if UNITY_2017_1_OR_NEWER
        private IFuture<Gs2.Gs2SerialKey.Model.CampaignModel> GetFuture(
            GetCampaignModelRequest request
        ) => GetAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        private async UniTask<Gs2.Gs2SerialKey.Model.CampaignModel> GetAsync(
        #else
        private async Task<Gs2.Gs2SerialKey.Model.CampaignModel> GetAsync(
        #endif
            GetCampaignModelRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithCampaignModelName(this.CampaignModelName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.GetCampaignModelAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            return result?.Item;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2SerialKey.Domain.Model.IssueJobDomain> IssueFuture(
            IssueRequest request
        ) => IssueAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2SerialKey.Domain.Model.IssueJobDomain> IssueAsync(
        #else
        public async Task<Gs2.Gs2SerialKey.Domain.Model.IssueJobDomain> IssueAsync(
        #endif
            IssueRequest request
        ) {
            request = request
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
                .WithNamespaceName(this.NamespaceName)
                .WithCampaignModelName(this.CampaignModelName);
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.IssueAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2SerialKey.Domain.Model.IssueJobDomain(
                this._gs2,
                this.NamespaceName,
                this.CampaignModelName,
                result?.Item?.Name
            );

            return domain;
        }

    }

    public partial class CampaignModelDomain {

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2SerialKey.Model.CampaignModel> ModelFuture() => ModelAsync().ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2SerialKey.Model.CampaignModel> ModelAsync()
        #else
        public async Task<Gs2.Gs2SerialKey.Model.CampaignModel> ModelAsync()
        #endif
        {
            // Read without the lock first: a cached value does not need to wait for anyone.
            var (cached, isCached) = (null as Gs2.Gs2SerialKey.Model.CampaignModel).GetCache(
                this._gs2.Cache,
                this.NamespaceName,
                this.CampaignModelName,
                null
            );
            if (isCached) {
                return cached;
            }
            using (await this._gs2.Cache.GetLockObject<Gs2.Gs2SerialKey.Model.CampaignModel>(
                        (null as Gs2.Gs2SerialKey.Model.CampaignModel).CacheParentKey(
                            this.NamespaceName,
                            null
                        ),
                        (null as Gs2.Gs2SerialKey.Model.CampaignModel).CacheKey(
                            this.CampaignModelName
                        )
                    ).LockAsync()) {
                var (value, find) = (null as Gs2.Gs2SerialKey.Model.CampaignModel).GetCache(
                    this._gs2.Cache,
                    this.NamespaceName,
                    this.CampaignModelName,
                    null
                );
                if (find) {
                    return value;
                }
                return await (null as Gs2.Gs2SerialKey.Model.CampaignModel).FetchAsync(
                    this._gs2.Cache,
                    this.NamespaceName,
                    this.CampaignModelName,
                    null,
                    () => this.GetAsync(
                        new GetCampaignModelRequest()
                    )
                );
            }
        }

        #if UNITY_2017_1_OR_NEWER
            #if GS2_ENABLE_UNITASK
        [Obsolete("The name has been changed to ModelAsync.")]
        public UniTask<Gs2.Gs2SerialKey.Model.CampaignModel> Model() => ModelAsync();
            #else
        [Obsolete("The name has been changed to ModelFuture.")]
        public IFuture<Gs2.Gs2SerialKey.Model.CampaignModel> Model() => ModelFuture();
            #endif
        #else
        [Obsolete("The name has been changed to ModelAsync.")]
        public Task<Gs2.Gs2SerialKey.Model.CampaignModel> Model() => ModelAsync();
        #endif


        public void Invalidate()
        {
            (null as Gs2.Gs2SerialKey.Model.CampaignModel).DeleteCache(
                this._gs2.Cache,
                this.NamespaceName,
                this.CampaignModelName,
                null
            );
        }

        public ulong Subscribe(Action<Gs2.Gs2SerialKey.Model.CampaignModel> callback)
        {
            return this._gs2.Cache.Subscribe(
                (null as Gs2.Gs2SerialKey.Model.CampaignModel).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                (null as Gs2.Gs2SerialKey.Model.CampaignModel).CacheKey(
                    this.CampaignModelName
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
            this._gs2.Cache.Unsubscribe<Gs2.Gs2SerialKey.Model.CampaignModel>(
                (null as Gs2.Gs2SerialKey.Model.CampaignModel).CacheParentKey(
                    this.NamespaceName,
                    null
                ),
                (null as Gs2.Gs2SerialKey.Model.CampaignModel).CacheKey(
                    this.CampaignModelName
                ),
                callbackId
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Future<ulong> SubscribeWithInitialCallFuture(Action<Gs2.Gs2SerialKey.Model.CampaignModel> callback) =>
            SubscribeWithInitialCallAsync(callback).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2SerialKey.Model.CampaignModel> callback)
        #else
        public async Task<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Gs2SerialKey.Model.CampaignModel> callback)
        #endif
        {
            var item = await ModelAsync();
            var callbackId = Subscribe(callback);
            callback.Invoke(item);
            return callbackId;
        }

    }
}
