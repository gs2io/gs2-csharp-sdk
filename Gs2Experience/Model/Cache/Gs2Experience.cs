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

namespace Gs2.Gs2Experience.Model.Cache
{
    public static class Gs2Experience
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
                case "levelSync":
                    return Gs2.Gs2Experience.Model.LevelSync.FromJson(JsonMapper.ToObject(payload))
                        ?.PutUserData(cache, namespaceName, userId, timeOffset);
                case "status":
                    return Gs2.Gs2Experience.Model.Status.FromJson(JsonMapper.ToObject(payload))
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
                case "levelSync":
                    cache.SetListCached<Gs2.Gs2Experience.Model.LevelSync>(parentKey);
                    return true;
                case "status":
                    cache.SetListCached<Gs2.Gs2Experience.Model.Status>(parentKey);
                    return true;
            }
            return false;
        }

        public static void SetUserDataLoaded(
            CacheDatabase cache,
            string userId,
            int? timeOffset
        ) {
            cache.SetListGroupCached<Gs2.Gs2Experience.Model.Status>(parentKey => {
                var parts = parentKey.Split(':');
                return parts.Length >= 5 && parentKey == (null as Gs2.Gs2Experience.Model.Status).CacheParentKey(
                    parts[1],
                    userId,
                    timeOffset
                );
            });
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
                var items = Array.Empty<(string, string, Gs2.Gs2Experience.Model.ExperienceModel)>();
                try {
                    items = entries.Where(v => v.kind == "experienceModel").Select(v => {
                        var item = Gs2.Gs2Experience.Model.ExperienceModel.FromJson(JsonMapper.ToObject(v.payload));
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
                    parentKey => parentKey.StartsWith("experience:" + namespaceName + ":", StringComparison.Ordinal),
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
                case "describeExperienceModelMasters":
                    Result.DescribeExperienceModelMastersResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeExperienceModelMastersRequest.FromJson(requestPayload)
                    );
                    break;
                case "createExperienceModelMaster":
                    Result.CreateExperienceModelMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.CreateExperienceModelMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "getExperienceModelMaster":
                    Result.GetExperienceModelMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetExperienceModelMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "updateExperienceModelMaster":
                    Result.UpdateExperienceModelMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.UpdateExperienceModelMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "deleteExperienceModelMaster":
                    Result.DeleteExperienceModelMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DeleteExperienceModelMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeExperienceModels":
                    Result.DescribeExperienceModelsResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeExperienceModelsRequest.FromJson(requestPayload)
                    );
                    break;
                case "getExperienceModel":
                    Result.GetExperienceModelResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetExperienceModelRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeThresholdMasters":
                    Result.DescribeThresholdMastersResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeThresholdMastersRequest.FromJson(requestPayload)
                    );
                    break;
                case "createThresholdMaster":
                    Result.CreateThresholdMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.CreateThresholdMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "getThresholdMaster":
                    Result.GetThresholdMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetThresholdMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "updateThresholdMaster":
                    Result.UpdateThresholdMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.UpdateThresholdMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "deleteThresholdMaster":
                    Result.DeleteThresholdMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DeleteThresholdMasterRequest.FromJson(requestPayload)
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
                case "getCurrentExperienceMaster":
                    Result.GetCurrentExperienceMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetCurrentExperienceMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "preUpdateCurrentExperienceMaster":
                    Result.PreUpdateCurrentExperienceMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.PreUpdateCurrentExperienceMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "updateCurrentExperienceMaster":
                    Result.UpdateCurrentExperienceMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.UpdateCurrentExperienceMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "updateCurrentExperienceMasterFromGitHub":
                    Result.UpdateCurrentExperienceMasterFromGitHubResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.UpdateCurrentExperienceMasterFromGitHubRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeStatuses":
                    Result.DescribeStatusesResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeStatusesRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeStatusesByUserId":
                    Result.DescribeStatusesByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeStatusesByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "getStatus":
                    Result.GetStatusResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetStatusRequest.FromJson(requestPayload)
                    );
                    break;
                case "getStatusByUserId":
                    Result.GetStatusByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetStatusByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "getStatusWithSignature":
                    Result.GetStatusWithSignatureResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetStatusWithSignatureRequest.FromJson(requestPayload)
                    );
                    break;
                case "getStatusWithSignatureByUserId":
                    Result.GetStatusWithSignatureByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetStatusWithSignatureByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "addExperienceByUserId":
                    Result.AddExperienceByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.AddExperienceByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "subExperience":
                    Result.SubExperienceResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.SubExperienceRequest.FromJson(requestPayload)
                    );
                    break;
                case "subExperienceByUserId":
                    Result.SubExperienceByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.SubExperienceByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "setExperienceByUserId":
                    Result.SetExperienceByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.SetExperienceByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "addRankCapByUserId":
                    Result.AddRankCapByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.AddRankCapByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "subRankCap":
                    Result.SubRankCapResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.SubRankCapRequest.FromJson(requestPayload)
                    );
                    break;
                case "subRankCapByUserId":
                    Result.SubRankCapByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.SubRankCapByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "setRankCapByUserId":
                    Result.SetRankCapByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.SetRankCapByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "deleteStatusByUserId":
                    Result.DeleteStatusByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DeleteStatusByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "verifyRank":
                    Result.VerifyRankResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.VerifyRankRequest.FromJson(requestPayload)
                    );
                    break;
                case "verifyRankByUserId":
                    Result.VerifyRankByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.VerifyRankByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "verifyRankCap":
                    Result.VerifyRankCapResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.VerifyRankCapRequest.FromJson(requestPayload)
                    );
                    break;
                case "verifyRankCapByUserId":
                    Result.VerifyRankCapByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.VerifyRankCapByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "multiplyAcquireActionsByUserId":
                    Result.MultiplyAcquireActionsByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.MultiplyAcquireActionsByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "getLevelSync":
                    Result.GetLevelSyncResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetLevelSyncRequest.FromJson(requestPayload)
                    );
                    break;
                case "getLevelSyncByUserId":
                    Result.GetLevelSyncByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetLevelSyncByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "setLevelSync":
                    Result.SetLevelSyncResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.SetLevelSyncRequest.FromJson(requestPayload)
                    );
                    break;
                case "setLevelSyncByUserId":
                    Result.SetLevelSyncByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.SetLevelSyncByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "setLevelSyncCapacityByUserId":
                    Result.SetLevelSyncCapacityByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.SetLevelSyncCapacityByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "addLevelSyncCapacityByUserId":
                    Result.AddLevelSyncCapacityByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.AddLevelSyncCapacityByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "subLevelSyncCapacity":
                    Result.SubLevelSyncCapacityResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.SubLevelSyncCapacityRequest.FromJson(requestPayload)
                    );
                    break;
                case "subLevelSyncCapacityByUserId":
                    Result.SubLevelSyncCapacityByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.SubLevelSyncCapacityByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "deleteLevelSyncByUserId":
                    Result.DeleteLevelSyncByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DeleteLevelSyncByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
            }
        }
    }
}