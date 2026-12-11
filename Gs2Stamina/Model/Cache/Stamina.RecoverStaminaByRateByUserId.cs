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
using Gs2.Gs2Stamina.Request;
using Gs2.Gs2Stamina.Result;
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

namespace Gs2.Gs2Stamina.Model.Cache
{
    public static partial class StaminaExt
    {
        public static void PutCache(
            this RecoverStaminaByRateByUserIdResult self,
            CacheDatabase cache,
            string userId,
            int? timeOffset,
            RecoverStaminaByRateByUserIdRequest request
        ) {
            self.Item?.PutCache(
                cache,
                request.NamespaceName,
                self?.Item?.UserId,
                self.Item.StaminaName,
                timeOffset
            );
            self.StaminaModel?.PutCache(
                cache,
                request.NamespaceName,
                self.Item.StaminaName,
                timeOffset
            );
        }

#if UNITY_2017_1_OR_NEWER
        public static IFuture<RecoverStaminaByRateByUserIdResult> InvokeFuture(
            this RecoverStaminaByRateByUserIdRequest request,
            CacheDatabase cache,
            string userId,
            int? timeOffset,
            Func<IFuture<RecoverStaminaByRateByUserIdResult>> invokeImpl
        )
        {
            IEnumerator Impl(IFuture<RecoverStaminaByRateByUserIdResult> self)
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
            return new Gs2InlineFuture<RecoverStaminaByRateByUserIdResult>(Impl);
        }
#endif

#if GS2_ENABLE_UNITASK
        public static async UniTask<RecoverStaminaByRateByUserIdResult> InvokeAsync(
#else
        public static async Task<RecoverStaminaByRateByUserIdResult> InvokeAsync(
#endif
            this RecoverStaminaByRateByUserIdRequest request,
            CacheDatabase cache,
            string userId,
            int? timeOffset,
#if GS2_ENABLE_UNITASK
            Func<UniTask<RecoverStaminaByRateByUserIdResult>> invokeImpl
#elif UNITY_2017_1_OR_NEWER
            Func<TaskFuture<RecoverStaminaByRateByUserIdResult>> invokeImpl
#else
            Func<Task<RecoverStaminaByRateByUserIdResult>> invokeImpl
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