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
using System.Linq;
using System.Numerics;
using Gs2.Core.Exception;
using Gs2.Gs2Stamina.Request;

namespace Gs2.Gs2Stamina.Model.Transaction
{
    public static partial class StaminaExt
    {
        public static bool IsExecutable(
            this Stamina self,
            RecoverStaminaByRateByUserIdRequest request
        ) {
            var changed = self.SpeculativeExecution(request);
            try {
                changed.Validate();
                return true;
            }
            catch (Gs2Exception) {
                return false;
            }
        }

        public static Stamina SpeculativeExecution(
            this Stamina self,
            RecoverStaminaByRateByUserIdRequest request
        ) {
#if UNITY_2017_1_OR_NEWER
            UnityEngine.Debug.LogWarning("Speculative execution not supported on this action: Gs2Stamina:RecoverStaminaByRateByUserId");
#else
            System.Console.WriteLine("Speculative execution not supported on this action: Gs2Stamina:RecoverStaminaByRateByUserId");
#endif
            return self.Clone() as Stamina;
        }

        public static RecoverStaminaByRateByUserIdRequest Rate(
            this RecoverStaminaByRateByUserIdRequest request,
            double rate
        ) {
            request.RecoverRate = (int?) (request.RecoverRate * rate);
            return request;
        }
    }

    public static partial class RecoverStaminaByRateByUserIdRequestExt
    {
        public static RecoverStaminaByRateByUserIdRequest Rate(
            this RecoverStaminaByRateByUserIdRequest request,
            BigInteger rate
        ) {
            request.RecoverRate = (int?) ((request.RecoverRate ?? 0) * rate);
            return request;
        }
    }
}