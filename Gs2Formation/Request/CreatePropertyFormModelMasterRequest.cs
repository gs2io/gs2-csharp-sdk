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

#pragma warning disable CS0618 // Obsolete with a message

using System;
using System.Collections.Generic;
using System.Linq;
using Gs2.Core.Control;
using Gs2.Core.Model;
using Gs2.Gs2Formation.Model;
using Gs2.Util.LitJson;

#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2Formation.Request
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	public class CreatePropertyFormModelMasterRequest : Gs2Request<CreatePropertyFormModelMasterRequest>
	{
         public string NamespaceName { set; get; } = null!;
         public string Name { set; get; } = null!;
         public string Description { set; get; } = null!;
         public string Metadata { set; get; } = null!;
         public Gs2.Gs2Formation.Model.SlotModel[] Slots { set; get; } = null!;
         public string EnableUniquePropertyId { set; get; } = null!;
         public string UniquePropertyIdRegex { set; get; } = null!;
        public CreatePropertyFormModelMasterRequest WithNamespaceName(string namespaceName) {
            this.NamespaceName = namespaceName;
            return this;
        }
        public CreatePropertyFormModelMasterRequest WithName(string name) {
            this.Name = name;
            return this;
        }
        public CreatePropertyFormModelMasterRequest WithDescription(string description) {
            this.Description = description;
            return this;
        }
        public CreatePropertyFormModelMasterRequest WithMetadata(string metadata) {
            this.Metadata = metadata;
            return this;
        }
        public CreatePropertyFormModelMasterRequest WithSlots(Gs2.Gs2Formation.Model.SlotModel[] slots) {
            this.Slots = slots;
            return this;
        }
        public CreatePropertyFormModelMasterRequest WithEnableUniquePropertyId(string enableUniquePropertyId) {
            this.EnableUniquePropertyId = enableUniquePropertyId;
            return this;
        }
        public CreatePropertyFormModelMasterRequest WithUniquePropertyIdRegex(string uniquePropertyIdRegex) {
            this.UniquePropertyIdRegex = uniquePropertyIdRegex;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static CreatePropertyFormModelMasterRequest FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new CreatePropertyFormModelMasterRequest()
                .WithNamespaceName(!data.Keys.Contains("namespaceName") || data["namespaceName"] == null ? null : data["namespaceName"].ToString())
                .WithName(!data.Keys.Contains("name") || data["name"] == null ? null : data["name"].ToString())
                .WithDescription(!data.Keys.Contains("description") || data["description"] == null ? null : data["description"].ToString())
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : data["metadata"].ToString())
                .WithSlots(!data.Keys.Contains("slots") || data["slots"] == null || !data["slots"].IsArray ? null : data["slots"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2Formation.Model.SlotModel.FromJson(v);
                }).ToArray())
                .WithEnableUniquePropertyId(!data.Keys.Contains("enableUniquePropertyId") || data["enableUniquePropertyId"] == null ? null : data["enableUniquePropertyId"].ToString())
                .WithUniquePropertyIdRegex(!data.Keys.Contains("uniquePropertyIdRegex") || data["uniquePropertyIdRegex"] == null ? null : data["uniquePropertyIdRegex"].ToString());
        }

        public override JsonData ToJson()
        {
            JsonData slotsJsonData = null;
            if (Slots != null && Slots.Length > 0)
            {
                slotsJsonData = new JsonData();
                foreach (var slot in Slots)
                {
                    slotsJsonData.Add(slot.ToJson());
                }
            }
            return new JsonData {
                ["namespaceName"] = NamespaceName,
                ["name"] = Name,
                ["description"] = Description,
                ["metadata"] = Metadata,
                ["slots"] = slotsJsonData,
                ["enableUniquePropertyId"] = EnableUniquePropertyId,
                ["uniquePropertyIdRegex"] = UniquePropertyIdRegex,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (NamespaceName != null) {
                writer.WritePropertyName("namespaceName");
                writer.Write(NamespaceName.ToString());
            }
            if (Name != null) {
                writer.WritePropertyName("name");
                writer.Write(Name.ToString());
            }
            if (Description != null) {
                writer.WritePropertyName("description");
                writer.Write(Description.ToString());
            }
            if (Metadata != null) {
                writer.WritePropertyName("metadata");
                writer.Write(Metadata.ToString());
            }
            if (Slots != null) {
                writer.WritePropertyName("slots");
                writer.WriteArrayStart();
                foreach (var slot in Slots)
                {
                    if (slot != null) {
                        slot.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            if (EnableUniquePropertyId != null) {
                writer.WritePropertyName("enableUniquePropertyId");
                writer.Write(EnableUniquePropertyId.ToString());
            }
            if (UniquePropertyIdRegex != null) {
                writer.WritePropertyName("uniquePropertyIdRegex");
                writer.Write(UniquePropertyIdRegex.ToString());
            }
            writer.WriteObjectEnd();
        }

        public override string UniqueKey() {
            var key = "";
            key += NamespaceName + ":";
            key += Name + ":";
            key += Description + ":";
            key += Metadata + ":";
            key += Slots + ":";
            key += EnableUniquePropertyId + ":";
            key += UniquePropertyIdRegex + ":";
            return key;
        }
    }
}