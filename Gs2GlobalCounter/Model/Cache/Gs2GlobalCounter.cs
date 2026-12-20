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
using System.Collections.Generic;
using System.Linq;
using Gs2.Core.Domain;
using Gs2.Util.LitJson;

namespace Gs2.Gs2GlobalCounter.Model.Cache
{
    public static class Gs2GlobalCounter
    {
        public static string PutUserData(
            CacheDatabase cache,
            string namespaceName,
            string userId,
            int? timeOffset,
            string kind,
            string payload
        ) {
            switch (kind) {
                case "contribution":
                    return Gs2.Gs2GlobalCounter.Model.Contribution.FromJson(JsonMapper.ToObject(payload))
                        ?.PutUserData(cache, namespaceName, userId, timeOffset);
                case "receivedReward":
                    return Gs2.Gs2GlobalCounter.Model.ReceivedReward.FromJson(JsonMapper.ToObject(payload))
                        ?.PutUserData(cache, namespaceName, userId, timeOffset);
            }
            return null;
        }

        public static bool SetListCached(
            CacheDatabase cache,
            int? timeOffset,
            string kind,
            string parentKey
        ) {
            switch (kind) {
                case "contribution":
                    cache.SetListCached<Gs2.Gs2GlobalCounter.Model.Contribution>(parentKey);
                    return true;
                case "receivedReward":
                    cache.SetListCached<Gs2.Gs2GlobalCounter.Model.ReceivedReward>(parentKey);
                    return true;
            }
            return false;
        }

        public static void SetUserDataLoaded(
            CacheDatabase cache,
            string userId,
            int? timeOffset
        ) {
        }

        // ネームスペースのマスターデータを丸ごと入れ替え、明示的に消すまで残す。戻り値は入れた件数。
        // 読めないモデルが混ざった種別は、欠けた一覧を全件と見せないように入れず、今までどおり問い合わせさせる。
        // 購読者への通知は callbacks に足すので、全部入れ替えてから呼ぶ
        public static int ReplaceMasterData(
            CacheDatabase cache,
            string namespaceName,
            (string kind, string payload)[] entries,
            List<Action> callbacks
        ) {
            var loaded = 0;
            {
                var items = Array.Empty<(string, string, Gs2.Gs2GlobalCounter.Model.CounterModel)>();
                try {
                    items = entries.Where(v => v.kind == "counterModel").Select(v => {
                        var item = Gs2.Gs2GlobalCounter.Model.CounterModel.FromJson(JsonMapper.ToObject(v.payload));
                        return (
                            item.CacheParentKey(
                                namespaceName,
                                null
                            ),
                            item.CacheKey(
                                item.Name
                            ),
                            item
                        );
                    }).ToArray();
                }
                catch (System.Exception) {
                    // 下の ReplaceLists が未取得に戻す
                }
                loaded += cache.ReplaceLists(
                    parentKey => parentKey.StartsWith("globalCounter:" + namespaceName + ":", StringComparison.Ordinal),
                    items,
                    callbacks
                );
            }
            return loaded;
        }

        public static void PutCache(
            CacheDatabase cache,
            string userId,
            string method, 
            string requestPayload, 
            string resultPayload
        ) {
            switch (method) {
                case "describeNamespaces":
                    Result.DescribeNamespacesResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeNamespacesRequest.FromJson(requestPayload)
                    );
                    break;
                case "createNamespace":
                    Result.CreateNamespaceResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.CreateNamespaceRequest.FromJson(requestPayload)
                    );
                    break;
                case "getNamespaceStatus":
                    Result.GetNamespaceStatusResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetNamespaceStatusRequest.FromJson(requestPayload)
                    );
                    break;
                case "getNamespace":
                    Result.GetNamespaceResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetNamespaceRequest.FromJson(requestPayload)
                    );
                    break;
                case "updateNamespace":
                    Result.UpdateNamespaceResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.UpdateNamespaceRequest.FromJson(requestPayload)
                    );
                    break;
                case "deleteNamespace":
                    Result.DeleteNamespaceResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DeleteNamespaceRequest.FromJson(requestPayload)
                    );
                    break;
                case "getServiceVersion":
                    Result.GetServiceVersionResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetServiceVersionRequest.FromJson(requestPayload)
                    );
                    break;
                case "dumpUserDataByUserId":
                    Result.DumpUserDataByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DumpUserDataByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "checkDumpUserDataByUserId":
                    Result.CheckDumpUserDataByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.CheckDumpUserDataByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "cleanUserDataByUserId":
                    Result.CleanUserDataByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.CleanUserDataByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "checkCleanUserDataByUserId":
                    Result.CheckCleanUserDataByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.CheckCleanUserDataByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "prepareImportUserDataByUserId":
                    Result.PrepareImportUserDataByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.PrepareImportUserDataByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "importUserDataByUserId":
                    Result.ImportUserDataByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.ImportUserDataByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "checkImportUserDataByUserId":
                    Result.CheckImportUserDataByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.CheckImportUserDataByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "getCounter":
                    Result.GetCounterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetCounterRequest.FromJson(requestPayload)
                    );
                    break;
                case "getCounters":
                    Result.GetCountersResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetCountersRequest.FromJson(requestPayload)
                    );
                    break;
                case "verifyCounterValueByUserId":
                    Result.VerifyCounterValueByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.VerifyCounterValueByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeContributions":
                    Result.DescribeContributionsResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeContributionsRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeContributionsByUserId":
                    Result.DescribeContributionsByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeContributionsByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "getContribution":
                    Result.GetContributionResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetContributionRequest.FromJson(requestPayload)
                    );
                    break;
                case "getContributionByUserId":
                    Result.GetContributionByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetContributionByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "increaseByUserId":
                    Result.IncreaseByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.IncreaseByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "countUpByUserId":
                    Result.CountUpByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.CountUpByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "decreaseByUserId":
                    Result.DecreaseByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DecreaseByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "verifyContributionByUserId":
                    Result.VerifyContributionByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.VerifyContributionByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeReceivedRewards":
                    Result.DescribeReceivedRewardsResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeReceivedRewardsRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeReceivedRewardsByUserId":
                    Result.DescribeReceivedRewardsByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeReceivedRewardsByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "getReceivedReward":
                    Result.GetReceivedRewardResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetReceivedRewardRequest.FromJson(requestPayload)
                    );
                    break;
                case "getReceivedRewardByUserId":
                    Result.GetReceivedRewardByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetReceivedRewardByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "receiveReward":
                    Result.ReceiveRewardResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.ReceiveRewardRequest.FromJson(requestPayload)
                    );
                    break;
                case "receiveRewardByUserId":
                    Result.ReceiveRewardByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.ReceiveRewardByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "markReceivedByUserId":
                    Result.MarkReceivedByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.MarkReceivedByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeCounterModelMasters":
                    Result.DescribeCounterModelMastersResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeCounterModelMastersRequest.FromJson(requestPayload)
                    );
                    break;
                case "createCounterModelMaster":
                    Result.CreateCounterModelMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.CreateCounterModelMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "getCounterModelMaster":
                    Result.GetCounterModelMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetCounterModelMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "updateCounterModelMaster":
                    Result.UpdateCounterModelMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.UpdateCounterModelMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "deleteCounterModelMaster":
                    Result.DeleteCounterModelMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DeleteCounterModelMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "exportMaster":
                    Result.ExportMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.ExportMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "getCurrentCounterMaster":
                    Result.GetCurrentCounterMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetCurrentCounterMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "preUpdateCurrentCounterMaster":
                    Result.PreUpdateCurrentCounterMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.PreUpdateCurrentCounterMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "updateCurrentCounterMaster":
                    Result.UpdateCurrentCounterMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.UpdateCurrentCounterMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "updateCurrentCounterMasterFromGitHub":
                    Result.UpdateCurrentCounterMasterFromGitHubResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.UpdateCurrentCounterMasterFromGitHubRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeCounterModels":
                    Result.DescribeCounterModelsResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeCounterModelsRequest.FromJson(requestPayload)
                    );
                    break;
                case "getCounterModel":
                    Result.GetCounterModelResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetCounterModelRequest.FromJson(requestPayload)
                    );
                    break;
            }
        }
    }
}