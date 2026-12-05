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
using Gs2.Gs2Grade.Model;
using Gs2.Util.LitJson;

#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2Grade.Result
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	public class SubGradeByUserIdResult : IResult
	{
        public Gs2.Gs2Grade.Model.Status Item { set; get; }
        public string ExperienceNamespaceName { set; get; }
        public Gs2.Gs2Experience.Model.Status ExperienceStatus { set; get; }
        public Gs2.Core.Model.AcquireAction[] RevertAcquireActions { set; get; }
        public ResultMetadata Metadata { set; get; }

        public SubGradeByUserIdResult WithItem(Gs2.Gs2Grade.Model.Status item) {
            this.Item = item;
            return this;
        }

        public SubGradeByUserIdResult WithExperienceNamespaceName(string experienceNamespaceName) {
            this.ExperienceNamespaceName = experienceNamespaceName;
            return this;
        }

        public SubGradeByUserIdResult WithExperienceStatus(Gs2.Gs2Experience.Model.Status experienceStatus) {
            this.ExperienceStatus = experienceStatus;
            return this;
        }

        public SubGradeByUserIdResult WithRevertAcquireActions(Gs2.Core.Model.AcquireAction[] revertAcquireActions) {
            this.RevertAcquireActions = revertAcquireActions;
            return this;
        }

        public SubGradeByUserIdResult WithMetadata(ResultMetadata metadata) {
            this.Metadata = metadata;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static SubGradeByUserIdResult FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new SubGradeByUserIdResult()
                .WithItem(!data.Keys.Contains("item") || data["item"] == null ? null : Gs2.Gs2Grade.Model.Status.FromJson(data["item"]))
                .WithExperienceNamespaceName(!data.Keys.Contains("experienceNamespaceName") || data["experienceNamespaceName"] == null ? null : data["experienceNamespaceName"].ToString())
                .WithExperienceStatus(!data.Keys.Contains("experienceStatus") || data["experienceStatus"] == null ? null : Gs2.Gs2Experience.Model.Status.FromJson(data["experienceStatus"]))
                .WithRevertAcquireActions(!data.Keys.Contains("revertAcquireActions") || data["revertAcquireActions"] == null || !data["revertAcquireActions"].IsArray ? null : data["revertAcquireActions"].Cast<JsonData>().Select(v => {
                    return Gs2.Core.Model.AcquireAction.FromJson(v);
                }).ToArray())
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : ResultMetadata.FromJson(data["metadata"]));
        }

        public JsonData ToJson()
        {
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
                ["experienceNamespaceName"] = ExperienceNamespaceName,
                ["experienceStatus"] = ExperienceStatus?.ToJson(),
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
            if (ExperienceNamespaceName != null) {
                writer.WritePropertyName("experienceNamespaceName");
                writer.Write(ExperienceNamespaceName.ToString());
            }
            if (ExperienceStatus != null) {
                ExperienceStatus.WriteJson(writer);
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