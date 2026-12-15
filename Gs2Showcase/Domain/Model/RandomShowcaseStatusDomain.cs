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

    public partial class RandomShowcaseStatusDomain {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2ShowcaseRestClient _client;
/* diff --- start
        public string NamespaceName { get; } = null!;
        public string UserId { get; } = null!;
        public string ShowcaseName { get; } = null!;
 diff --- end */
/* diff +++ start */
        public string NamespaceName { get; }
        public string UserId { get; }
        public string ShowcaseName { get; }
/* diff +++ end */

        public RandomShowcaseStatusDomain(
            Gs2.Core.Domain.Gs2 gs2,
            string namespaceName,
            string userId,
            string showcaseName
        ) {
            this._gs2 = gs2;
            this._client = new Gs2ShowcaseRestClient(
                gs2.RestSession
            );
            this.NamespaceName = namespaceName;
            this.UserId = userId;
            this.ShowcaseName = showcaseName;
        }

    }

    public partial class RandomShowcaseStatusDomain {

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain> IncrementPurchaseCountFuture(
            IncrementPurchaseCountByUserIdRequest request
        ) => IncrementPurchaseCountAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain> IncrementPurchaseCountAsync(
        #else
        public async Task<Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain> IncrementPurchaseCountAsync(
        #endif
            IncrementPurchaseCountByUserIdRequest request
        ) {
            request = request
/* diff --- start
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
 diff --- end */
                .WithNamespaceName(this.NamespaceName)
/* diff --- start
                .WithShowcaseName(this.ShowcaseName)
                .WithUserId(this.UserId);
 diff --- end */
/* diff +++ start */
                .WithUserId(this.UserId)
                .WithShowcaseName(this.ShowcaseName);
/* diff +++ end */
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.IncrementPurchaseCountByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
                result?.Item?.ShowcaseName,
                request.DisplayItemName
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain> DecrementPurchaseCountFuture(
            DecrementPurchaseCountByUserIdRequest request
        ) => DecrementPurchaseCountAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain> DecrementPurchaseCountAsync(
        #else
        public async Task<Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain> DecrementPurchaseCountAsync(
        #endif
            DecrementPurchaseCountByUserIdRequest request
        ) {
            request = request
/* diff --- start
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
 diff --- end */
                .WithNamespaceName(this.NamespaceName)
/* diff --- start
                .WithShowcaseName(this.ShowcaseName)
                .WithUserId(this.UserId);
 diff --- end */
/* diff +++ start */
                .WithUserId(this.UserId)
                .WithShowcaseName(this.ShowcaseName);
/* diff +++ end */
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.DecrementPurchaseCountByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
                result?.Item?.ShowcaseName,
                request.DisplayItemName
            );

            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain[]> ForceReDrawFuture(
            ForceReDrawByUserIdRequest request
        ) => ForceReDrawAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain[]> ForceReDrawAsync(
        #else
        public async Task<Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain[]> ForceReDrawAsync(
        #endif
            ForceReDrawByUserIdRequest request
        ) {
            request = request
/* diff --- start
                .WithContextStack(string.IsNullOrEmpty(request.ContextStack) ? this._gs2.DefaultContextStack : request.ContextStack)
 diff --- end */
                .WithNamespaceName(this.NamespaceName)
/* diff --- start
                .WithShowcaseName(this.ShowcaseName)
                .WithUserId(this.UserId);
 diff --- end */
/* diff +++ start */
                .WithUserId(this.UserId)
                .WithShowcaseName(this.ShowcaseName);
/* diff +++ end */
            var result = await request.InvokeAsync(
                _gs2.Cache,
                this.UserId,
                null,
                () => this._client.ForceReDrawByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = result?.Items?.Select(v => new Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain(
                this._gs2,
                this.NamespaceName,
                this.UserId,
                v?.ShowcaseName,
/* diff --- start
                this.DisplayItemName
 diff --- end */
                v?.Name /* diff +++ */
            )).ToArray() ?? Array.Empty<Gs2.Gs2Showcase.Domain.Model.RandomDisplayItemDomain>();
            return domain;
        }

    }

    public partial class RandomShowcaseStatusDomain {

    }
}
