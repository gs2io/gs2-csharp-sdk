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
using System;
using System.Collections.Generic;
using System.Linq;
using Gs2.Core.Control;
using Gs2.Core.Model;
using Gs2.Gs2Mission.Model;
using Gs2.Util.LitJson;

#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2Mission.Result
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	public class DecreaseCounterByUserIdResult : IResult
	{
        public Gs2.Gs2Mission.Model.Counter Item { set; get; }
        public Gs2.Gs2Mission.Model.Complete[] ChangedCompletes { set; get; }
        public Gs2.Gs2Mission.Model.CompletedMissionTask[] NewlyCompletedMissionTasks { set; get; }
        public Gs2.Core.Model.AcquireAction[] RevertAcquireActions { set; get; }
        public ResultMetadata Metadata { set; get; }

        public DecreaseCounterByUserIdResult WithItem(Gs2.Gs2Mission.Model.Counter item) {
            this.Item = item;
            return this;
        }

        public DecreaseCounterByUserIdResult WithChangedCompletes(Gs2.Gs2Mission.Model.Complete[] changedCompletes) {
            this.ChangedCompletes = changedCompletes;
            return this;
        }

        public DecreaseCounterByUserIdResult WithNewlyCompletedMissionTasks(Gs2.Gs2Mission.Model.CompletedMissionTask[] newlyCompletedMissionTasks) {
            this.NewlyCompletedMissionTasks = newlyCompletedMissionTasks;
            return this;
        }

        public DecreaseCounterByUserIdResult WithRevertAcquireActions(Gs2.Core.Model.AcquireAction[] revertAcquireActions) {
            this.RevertAcquireActions = revertAcquireActions;
            return this;
        }

        public DecreaseCounterByUserIdResult WithMetadata(ResultMetadata metadata) {
            this.Metadata = metadata;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static DecreaseCounterByUserIdResult FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new DecreaseCounterByUserIdResult()
                .WithItem(!data.Keys.Contains("item") || data["item"] == null ? null : Gs2.Gs2Mission.Model.Counter.FromJson(data["item"]))
                .WithChangedCompletes(!data.Keys.Contains("changedCompletes") || data["changedCompletes"] == null || !data["changedCompletes"].IsArray ? null : data["changedCompletes"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2Mission.Model.Complete.FromJson(v);
                }).ToArray())
                .WithNewlyCompletedMissionTasks(!data.Keys.Contains("newlyCompletedMissionTasks") || data["newlyCompletedMissionTasks"] == null || !data["newlyCompletedMissionTasks"].IsArray ? null : data["newlyCompletedMissionTasks"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2Mission.Model.CompletedMissionTask.FromJson(v);
                }).ToArray())
                .WithRevertAcquireActions(!data.Keys.Contains("revertAcquireActions") || data["revertAcquireActions"] == null || !data["revertAcquireActions"].IsArray ? null : data["revertAcquireActions"].Cast<JsonData>().Select(v => {
                    return Gs2.Core.Model.AcquireAction.FromJson(v);
                }).ToArray())
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : ResultMetadata.FromJson(data["metadata"]));
        }

        public JsonData ToJson()
        {
            JsonData changedCompletesJsonData = null;
            if (ChangedCompletes != null && ChangedCompletes.Length > 0)
            {
                changedCompletesJsonData = new JsonData();
                foreach (var changedComplete in ChangedCompletes)
                {
                    changedCompletesJsonData.Add(changedComplete.ToJson());
                }
            }
            JsonData newlyCompletedMissionTasksJsonData = null;
            if (NewlyCompletedMissionTasks != null && NewlyCompletedMissionTasks.Length > 0)
            {
                newlyCompletedMissionTasksJsonData = new JsonData();
                foreach (var newlyCompletedMissionTask in NewlyCompletedMissionTasks)
                {
                    newlyCompletedMissionTasksJsonData.Add(newlyCompletedMissionTask.ToJson());
                }
            }
            JsonData revertAcquireActionsJsonData = null;
            if (RevertAcquireActions != null && RevertAcquireActions.Length > 0)
            {
                revertAcquireActionsJsonData = new JsonData();
                foreach (var revertAcquireAction in RevertAcquireActions)
                {
                    revertAcquireActionsJsonData.Add(revertAcquireAction.ToJson());
                }
            }
            return new JsonData {
                ["item"] = Item?.ToJson(),
                ["changedCompletes"] = changedCompletesJsonData,
                ["newlyCompletedMissionTasks"] = newlyCompletedMissionTasksJsonData,
                ["revertAcquireActions"] = revertAcquireActionsJsonData,
                ["metadata"] = Metadata?.ToJson(),
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (Item != null) {
                Item.WriteJson(writer);
            }
            if (ChangedCompletes != null) {
                writer.WritePropertyName("changedCompletes");
                writer.WriteArrayStart();
                foreach (var changedComplete in ChangedCompletes)
                {
                    if (changedComplete != null) {
                        changedComplete.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            if (NewlyCompletedMissionTasks != null) {
                writer.WritePropertyName("newlyCompletedMissionTasks");
                writer.WriteArrayStart();
                foreach (var newlyCompletedMissionTask in NewlyCompletedMissionTasks)
                {
                    if (newlyCompletedMissionTask != null) {
                        newlyCompletedMissionTask.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            if (RevertAcquireActions != null) {
                writer.WritePropertyName("revertAcquireActions");
                writer.WriteArrayStart();
                foreach (var revertAcquireAction in RevertAcquireActions)
                {
                    if (revertAcquireAction != null) {
                        revertAcquireAction.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            if (Metadata != null) {
                writer.WritePropertyName("metadata");
                Metadata.WriteJson(writer);
            }
            writer.WriteObjectEnd();
        }
    }
}