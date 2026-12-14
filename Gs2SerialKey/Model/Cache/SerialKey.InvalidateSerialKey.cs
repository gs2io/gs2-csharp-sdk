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
using Gs2.Gs2SerialKey.Request;
using Gs2.Gs2SerialKey.Result;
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

namespace Gs2.Gs2SerialKey.Model.Cache
{
    public static partial class SerialKeyExt
    {
        public static void PutCache(
            this InvalidateSerialKeyResult self,
            CacheDatabase cache,
            string userId,
            int? timeOffset,
            InvalidateSerialKeyRequest request
        ) {
            self.Item?.PutCache(
                cache,
                request.NamespaceName,
                userId,
                self.Item.Code,
                timeOffset
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<InvalidateSerialKeyResult> InvokeFuture(
            this InvalidateSerialKeyRequest request,
            CacheDatabase cache,
            string userId,
            int? timeOffset,
            Func<IFuture<InvalidateSerialKeyResult>> invokeImpl
        )
        {
            IEnumerator Impl(IFuture<InvalidateSerialKeyResult> self)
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
            return new Gs2InlineFuture<InvalidateSerialKeyResult>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<InvalidateSerialKeyResult> InvokeAsync(
#else
        public static async Task<InvalidateSerialKeyResult> InvokeAsync(
#endif
            this InvalidateSerialKeyRequest request,
            CacheDatabase cache,
            string userId,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<InvalidateSerialKeyResult>> invokeImpl
#elif UNITY_2017_1_OR_NEWER
            Func<TaskFuture<InvalidateSerialKeyResult>> invokeImpl
#else
            Func<Task<InvalidateSerialKeyResult>> invokeImpl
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