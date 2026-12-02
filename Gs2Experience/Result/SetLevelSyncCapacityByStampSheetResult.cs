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
using Gs2.Gs2Experience.Model;
using Gs2.Util.LitJson;

#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2Experience.Result
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	public class SetLevelSyncCapacityByStampSheetResult : IResult
	{
        public Gs2.Gs2Experience.Model.LevelSync Item { set; get; }
        public Gs2.Gs2Experience.Model.LevelSync Old { set; get; }
        public Gs2.Gs2Experience.Model.ExperienceModel ExperienceModel { set; get; }
        public ResultMetadata Metadata { set; get; }

        public SetLevelSyncCapacityByStampSheetResult WithItem(Gs2.Gs2Experience.Model.LevelSync item) {
            this.Item = item;
            return this;
        }

        public SetLevelSyncCapacityByStampSheetResult WithOld(Gs2.Gs2Experience.Model.LevelSync old) {
            this.Old = old;
            return this;
        }

        public SetLevelSyncCapacityByStampSheetResult WithExperienceModel(Gs2.Gs2Experience.Model.ExperienceModel experienceModel) {
            this.ExperienceModel = experienceModel;
            return this;
        }

        public SetLevelSyncCapacityByStampSheetResult WithMetadata(ResultMetadata metadata) {
            this.Metadata = metadata;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static SetLevelSyncCapacityByStampSheetResult FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new SetLevelSyncCapacityByStampSheetResult()
                .WithItem(!data.Keys.Contains("item") || data["item"] == null ? null : Gs2.Gs2Experience.Model.LevelSync.FromJson(data["item"]))
                .WithOld(!data.Keys.Contains("old") || data["old"] == null ? null : Gs2.Gs2Experience.Model.LevelSync.FromJson(data["old"]))
                .WithExperienceModel(!data.Keys.Contains("experienceModel") || data["experienceModel"] == null ? null : Gs2.Gs2Experience.Model.ExperienceModel.FromJson(data["experienceModel"]))
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : ResultMetadata.FromJson(data["metadata"]));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["item"] = Item?.ToJson(),
                ["old"] = Old?.ToJson(),
                ["experienceModel"] = ExperienceModel?.ToJson(),
                ["metadata"] = Metadata?.ToJson(),
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (Item != null) {
                Item.WriteJson(writer);
            }
            if (Old != null) {
                Old.WriteJson(writer);
            }
            if (ExperienceModel != null) {
                ExperienceModel.WriteJson(writer);
            }
            if (Metadata != null) {
                writer.WritePropertyName("metadata");
                Metadata.WriteJson(writer);
            }
            writer.WriteObjectEnd();
        }
    }
}