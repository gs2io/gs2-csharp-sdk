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
using Gs2.Gs2GlobalCounter.Request;

namespace Gs2.Gs2GlobalCounter.Model.Transaction
{
    public static partial class ReceivedRewardExt
    {
        public static bool IsExecutable(
            this ReceivedReward self,
            MarkReceivedByUserIdRequest request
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

        public static ReceivedReward SpeculativeExecution(
            this ReceivedReward self,
            MarkReceivedByUserIdRequest request
        ) {
#if UNITY_2017_1_OR_NEWER
            UnityEngine.Debug.LogWarning("Speculative execution not supported on this action: Gs2GlobalCounter:MarkReceivedByUserId");
#else
            System.Console.WriteLine("Speculative execution not supported on this action: Gs2GlobalCounter:MarkReceivedByUserId");
#endif
            return self.Clone() as ReceivedReward;
        }

        public static MarkReceivedByUserIdRequest Rate(
            this MarkReceivedByUserIdRequest request,
            double rate
        ) {
            throw new NotSupportedException($"not supported rate action Gs2GlobalCounter:MarkReceivedByUserId");
        }
    }

    public static partial class MarkReceivedByUserIdRequestExt
    {
        public static MarkReceivedByUserIdRequest Rate(
            this MarkReceivedByUserIdRequest request,
            BigInteger rate
        ) {
            throw new NotSupportedException($"not supported rate action Gs2GlobalCounter:MarkReceivedByUserId");
        }
    }
}