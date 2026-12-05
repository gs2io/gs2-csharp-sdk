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
using Gs2.Core.Control;
using Gs2.Core.Model;
using Gs2.Gs2Ranking2.Request;
using Gs2.Util.LitJson;

namespace Gs2.Gs2Ranking2.Model
{
    public static class StampAction
    {
        public static Gs2Request ToRequest(Gs2.Core.Model.ConsumeAction action) {
            switch (action.Action) {
                case "Gs2Ranking2:VerifyGlobalRankingScoreByUserId":
                    return VerifyGlobalRankingScoreByUserIdRequest.FromJson(JsonMapper.ToObject(action.Request));
                case "Gs2Ranking2:CreateGlobalRankingReceivedRewardByUserId":
                    return CreateGlobalRankingReceivedRewardByUserIdRequest.FromJson(JsonMapper.ToObject(action.Request));
                case "Gs2Ranking2:VerifyClusterRankingScoreByUserId":
                    return VerifyClusterRankingScoreByUserIdRequest.FromJson(JsonMapper.ToObject(action.Request));
                case "Gs2Ranking2:CreateClusterRankingReceivedRewardByUserId":
                    return CreateClusterRankingReceivedRewardByUserIdRequest.FromJson(JsonMapper.ToObject(action.Request));
                case "Gs2Ranking2:VerifySubscribeRankingScoreByUserId":
                    return VerifySubscribeRankingScoreByUserIdRequest.FromJson(JsonMapper.ToObject(action.Request));
            }
            throw new ArgumentException($"unknown action {action.Action}");
        }

        public static Gs2Request ToRequest(Gs2.Core.Model.VerifyAction action) {
            switch (action.Action) {
                case "Gs2Ranking2:VerifyGlobalRankingScoreByUserId":
                    return VerifyGlobalRankingScoreByUserIdRequest.FromJson(JsonMapper.ToObject(action.Request));
                case "Gs2Ranking2:VerifyClusterRankingScoreByUserId":
                    return VerifyClusterRankingScoreByUserIdRequest.FromJson(JsonMapper.ToObject(action.Request));
                case "Gs2Ranking2:VerifySubscribeRankingScoreByUserId":
                    return VerifySubscribeRankingScoreByUserIdRequest.FromJson(JsonMapper.ToObject(action.Request));
            }
            throw new ArgumentException($"unknown action {action.Action}");
        }

        public static Gs2Request ToRequest(Gs2.Core.Model.AcquireAction action) {
            switch (action.Action) {
                case "Gs2Ranking2:DeleteGlobalRankingReceivedRewardByUserId":
                    return DeleteGlobalRankingReceivedRewardByUserIdRequest.FromJson(JsonMapper.ToObject(action.Request));
                case "Gs2Ranking2:DeleteClusterRankingReceivedRewardByUserId":
                    return DeleteClusterRankingReceivedRewardByUserIdRequest.FromJson(JsonMapper.ToObject(action.Request));
            }
            throw new ArgumentException($"unknown action {action.Action}");
        }
    }
}