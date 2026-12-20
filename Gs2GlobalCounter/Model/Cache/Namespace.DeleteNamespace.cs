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
            this DeleteNamespaceResult self,
            CacheDatabase cache,
            string userId,
            int? timeOffset,
            DeleteNamespaceRequest request
        ) {
            (null as Namespace).DeleteCache(
                cache,
                request.NamespaceName,
                timeOffset
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<DeleteNamespaceResult> InvokeFuture(
            this DeleteNamespaceRequest request,
            CacheDatabase cache,
            string userId,
            int? timeOffset,
            Func<IFuture<DeleteNamespaceResult>> invokeImpl
        )
        {
            IEnumerator Impl(IFuture<DeleteNamespaceResult> self)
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
            return new Gs2InlineFuture<DeleteNamespaceResult>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<DeleteNamespaceResult> InvokeAsync(
#else
        public static async Task<DeleteNamespaceResult> InvokeAsync(
#endif
            this DeleteNamespaceRequest request,
            CacheDatabase cache,
            string userId,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<DeleteNamespaceResult>> invokeImpl
#elif UNITY_2017_1_OR_NEWER
            Func<TaskFuture<DeleteNamespaceResult>> invokeImpl
#else
            Func<Task<DeleteNamespaceResult>> invokeImpl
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