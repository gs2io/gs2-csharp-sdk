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

// ReSharper disable ConvertSwitchStatementToSwitchExpression

#pragma warning disable CS1522 // Empty switch block

using System;
using Gs2.Core.Domain;
using Gs2.Core.Net;
using Gs2.Core.Util;
using Gs2.Gs2GlobalCounter.Request;
using Gs2.Gs2GlobalCounter.Result;
#if UNITY_2017_1_OR_NEWER
using System.Collections;
#endif
#if GS2_ENABLE_UNITASK
using Cysharp.Threading;
using Cysharp.Threading.Tasks;
#else
using System.Threading;
using System.Threading.Tasks;
#endif

namespace Gs2.Gs2GlobalCounter.Model.Cache
{
    public static partial class NamespaceExt
    {
        public static void PutCache(
            this DescribeNamespacesResult self,
            CacheDatabase cache,
            string userId,
            int? timeOffset,
            DescribeNamespacesRequest request
        ) {
            foreach (var item in self.Items ?? Array.Empty<Namespace>())
            {
                item.PutCache(
                    cache,
                    item.Name,
                    timeOffset
                );
            }
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<DescribeNamespacesResult> InvokeFuture(
            this DescribeNamespacesRequest request,
            CacheDatabase cache,
            string userId,
            int? timeOffset,
            Func<IFuture<DescribeNamespacesResult>> invokeImpl
        )
        {
            IEnumerator Impl(IFuture<DescribeNamespacesResult> self)
            {
                var future = invokeImpl();
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }

                future.Result.PutCache(
                    cache,
                    userId,
                    timeOffset,
                    request
                );

                self.OnComplete(future.Result);
            }
            return new Gs2InlineFuture<DescribeNamespacesResult>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<DescribeNamespacesResult> InvokeAsync(
#else
        public static async Task<DescribeNamespacesResult> InvokeAsync(
#endif
            this DescribeNamespacesRequest request,
            CacheDatabase cache,
            string userId,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<DescribeNamespacesResult>> invokeImpl
#elif UNITY_2017_1_OR_NEWER
            Func<TaskFuture<DescribeNamespacesResult>> invokeImpl
#else
            Func<Task<DescribeNamespacesResult>> invokeImpl
#endif
        )
        {
            var result = await invokeImpl();
            result.PutCache(
                cache,
                userId,
                timeOffset,
                request
            );
            return result;
        }
    }
}