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

namespace Gs2.Gs2Dictionary.Model.Cache
{
    public static class Gs2Dictionary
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
                case "entry":
                    return Gs2.Gs2Dictionary.Model.Entry.FromJson(JsonMapper.ToObject(payload))
                        ?.PutUserData(cache, namespaceName, userId, timeOffset);
                case "like":
                    return Gs2.Gs2Dictionary.Model.Like.FromJson(JsonMapper.ToObject(payload))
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
                case "entry":
                    cache.SetListCached<Gs2.Gs2Dictionary.Model.Entry>(parentKey);
                    return true;
                case "like":
                    cache.SetListCached<Gs2.Gs2Dictionary.Model.Like>(parentKey);
                    return true;
            }
            return false;
        }

        public static void SetUserDataLoaded(
            CacheDatabase cache,
            string userId,
            int? timeOffset
        ) {
            cache.SetListGroupCached<Gs2.Gs2Dictionary.Model.Entry>(parentKey => {
                var parts = parentKey.Split(':');
                return parts.Length >= 5 && parentKey == (null as Gs2.Gs2Dictionary.Model.Entry).CacheParentKey(
                    parts[1],
                    userId,
                    timeOffset
                );
            });
            cache.SetListGroupCached<Gs2.Gs2Dictionary.Model.Like>(parentKey => {
                var parts = parentKey.Split(':');
                return parts.Length >= 5 && parentKey == (null as Gs2.Gs2Dictionary.Model.Like).CacheParentKey(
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
                var items = Array.Empty<(string, string, Gs2.Gs2Dictionary.Model.EntryModel)>();
                try {
                    items = entries.Where(v => v.kind == "entryModel").Select(v => {
                        var item = Gs2.Gs2Dictionary.Model.EntryModel.FromJson(JsonMapper.ToObject(v.payload));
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
                    parentKey => parentKey.StartsWith("dictionary:" + namespaceName + ":", StringComparison.Ordinal),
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
                case "describeEntryModels":
                    Result.DescribeEntryModelsResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeEntryModelsRequest.FromJson(requestPayload)
                    );
                    break;
                case "getEntryModel":
                    Result.GetEntryModelResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetEntryModelRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeEntryModelMasters":
                    Result.DescribeEntryModelMastersResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeEntryModelMastersRequest.FromJson(requestPayload)
                    );
                    break;
                case "createEntryModelMaster":
                    Result.CreateEntryModelMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.CreateEntryModelMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "getEntryModelMaster":
                    Result.GetEntryModelMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetEntryModelMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "updateEntryModelMaster":
                    Result.UpdateEntryModelMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.UpdateEntryModelMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "deleteEntryModelMaster":
                    Result.DeleteEntryModelMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DeleteEntryModelMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeEntries":
                    Result.DescribeEntriesResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeEntriesRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeEntriesByUserId":
                    Result.DescribeEntriesByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeEntriesByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "addEntriesByUserId":
                    Result.AddEntriesByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.AddEntriesByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "getEntry":
                    Result.GetEntryResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetEntryRequest.FromJson(requestPayload)
                    );
                    break;
                case "getEntryByUserId":
                    Result.GetEntryByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetEntryByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "getEntryWithSignature":
                    Result.GetEntryWithSignatureResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetEntryWithSignatureRequest.FromJson(requestPayload)
                    );
                    break;
                case "getEntryWithSignatureByUserId":
                    Result.GetEntryWithSignatureByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetEntryWithSignatureByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "resetByUserId":
                    Result.ResetByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.ResetByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "verifyEntry":
                    Result.VerifyEntryResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.VerifyEntryRequest.FromJson(requestPayload)
                    );
                    break;
                case "verifyEntryByUserId":
                    Result.VerifyEntryByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.VerifyEntryByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "deleteEntries":
                    Result.DeleteEntriesResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DeleteEntriesRequest.FromJson(requestPayload)
                    );
                    break;
                case "deleteEntriesByUserId":
                    Result.DeleteEntriesByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DeleteEntriesByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "verifyEntryCount":
                    Result.VerifyEntryCountResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.VerifyEntryCountRequest.FromJson(requestPayload)
                    );
                    break;
                case "verifyEntryCountByUserId":
                    Result.VerifyEntryCountByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.VerifyEntryCountByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeLikes":
                    Result.DescribeLikesResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeLikesRequest.FromJson(requestPayload)
                    );
                    break;
                case "describeLikesByUserId":
                    Result.DescribeLikesByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DescribeLikesByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "addLikes":
                    Result.AddLikesResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.AddLikesRequest.FromJson(requestPayload)
                    );
                    break;
                case "addLikesByUserId":
                    Result.AddLikesByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.AddLikesByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "getLike":
                    Result.GetLikeResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetLikeRequest.FromJson(requestPayload)
                    );
                    break;
                case "getLikeByUserId":
                    Result.GetLikeByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetLikeByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "resetLikes":
                    Result.ResetLikesResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.ResetLikesRequest.FromJson(requestPayload)
                    );
                    break;
                case "resetLikesByUserId":
                    Result.ResetLikesByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.ResetLikesByUserIdRequest.FromJson(requestPayload)
                    );
                    break;
                case "deleteLikes":
                    Result.DeleteLikesResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DeleteLikesRequest.FromJson(requestPayload)
                    );
                    break;
                case "deleteLikesByUserId":
                    Result.DeleteLikesByUserIdResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.DeleteLikesByUserIdRequest.FromJson(requestPayload)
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
                case "getCurrentEntryMaster":
                    Result.GetCurrentEntryMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.GetCurrentEntryMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "preUpdateCurrentEntryMaster":
                    Result.PreUpdateCurrentEntryMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.PreUpdateCurrentEntryMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "updateCurrentEntryMaster":
                    Result.UpdateCurrentEntryMasterResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.UpdateCurrentEntryMasterRequest.FromJson(requestPayload)
                    );
                    break;
                case "updateCurrentEntryMasterFromGitHub":
                    Result.UpdateCurrentEntryMasterFromGitHubResult.FromJson(resultPayload).PutCache(
                        cache,
                        userId,
                        null,
                        Request.UpdateCurrentEntryMasterFromGitHubRequest.FromJson(requestPayload)
                    );
                    break;
            }
        }
    }
}