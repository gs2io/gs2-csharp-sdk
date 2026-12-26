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

using System;
using System.Numerics;
using System.Collections;
using System.Reflection;
using Gs2.Core.SpeculativeExecutor;
using Gs2.Core.Domain;
using Gs2.Core.Util;
/* diff --- start
using Gs2.Core.Exception;
 diff --- end */
using Gs2.Core.Model; /* diff +++ */
using Gs2.Gs2Auth.Model;
using Gs2.Gs2Idle.Model; /* diff +++ */
using Gs2.Gs2Idle.Request;
using Gs2.Gs2Idle.Model.Cache;
using Gs2.Gs2Idle.Model.Transaction;
#if UNITY_2017_1_OR_NEWER
using UnityEngine;
#endif
#if GS2_ENABLE_UNITASK
using Cysharp.Threading.Tasks;
#else
using System.Threading.Tasks;
#endif

namespace Gs2.Gs2Idle.Domain.SpeculativeExecutor
{
    public static class SetMaximumIdleMinutesByUserIdSpeculativeExecutor {

        public static string Action() {
            return "Gs2Idle:SetMaximumIdleMinutesByUserId";
        }

/* diff +++ start */
        public static Status Transform(
            SetMaximumIdleMinutesByUserIdRequest request,
            Status item,
            long currentTimeMillis,
            string region = null,
            string ownerId = null
        ) {
            return item.SpeculativeExecutionAt(
                request,
                currentTimeMillis,
                region,
                ownerId
            );
        }

        public static void Commit(
            CacheDatabase cache,
            SetMaximumIdleMinutesByUserIdRequest request,
            Status item,
            string userId,
            int? timeOffset
        ) {
            item.PutCache(
                cache,
                request.NamespaceName,
                userId,
                request.CategoryName,
                timeOffset
            );
        }

/* diff +++ end */
#if UNITY_2017_1_OR_NEWER
        public static Gs2Future<Func<object>> ExecuteFuture(
            Gs2.Core.Domain.Gs2 domain,
            AccessToken accessToken,
            SetMaximumIdleMinutesByUserIdRequest request
        ) => ExecuteAsync(domain, accessToken, request).ToGs2Future();
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<Func<object>> ExecuteAsync(
#else
        public static async Task<Func<object>> ExecuteAsync(
#endif
            Gs2.Core.Domain.Gs2 domain,
            AccessToken accessToken,
            SetMaximumIdleMinutesByUserIdRequest request
        ) {
/* diff --- start
            var item = await domain.Idle.Namespace(
                request.NamespaceName
            ).AccessToken(
                accessToken
            ).Status(
                request.CategoryName
            ).ModelAsync();

            if (item == null) {
                return () => null;
 diff --- end */
/* diff +++ start */
            var prepared = request == null ? null :
                SetMaximumIdleMinutesByUserIdRequest.FromJson(request.ToJson());
            var preparedAccessToken = AccessToken.FromJson(accessToken?.ToJson());
            if (prepared?.UserId == "#{userId}") {
                prepared.UserId = preparedAccessToken?.UserId;
/* diff +++ end */
            }
/* diff --- start
            item = item.SpeculativeExecution(request);

            return () =>
            {
                item.PutCache(
                    domain.Cache,
                    request.NamespaceName,
                    request.UserId,
                    request.CategoryName,
                    null
                );
 diff --- end */
/* diff +++ start */
            if (domain?.RestSession == null ||
                string.IsNullOrEmpty(preparedAccessToken?.UserId) ||
                prepared?.UserId != preparedAccessToken.UserId ||
                string.IsNullOrEmpty(prepared.NamespaceName) ||
                string.IsNullOrEmpty(prepared.CategoryName)) {
/* diff +++ end */
                return null;
/* diff --- start
            };
 diff --- end */
/* diff +++ start */
            }
            var region = domain.RestSession.Region.DisplayName();
            var ownerId = domain.RestSession.OwnerId;
            var physicalTimeMillis = UnixTime.ToUnixTime(DateTime.UtcNow);
            var logicalTimeMillis = physicalTimeMillis +
                                    (long)(preparedAccessToken.TimeOffset ?? 0) * 1000L;
            return MaximumIdleMinutesSpeculativeExecutor.Prepare(
                domain,
                preparedAccessToken,
                prepared.NamespaceName,
                prepared.UserId,
                prepared.CategoryName,
                item => Transform(
                    prepared,
                    item,
                    logicalTimeMillis,
                    region,
                    ownerId
                )
            );
/* diff +++ end */
        }
    }
}
