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
using System.Text.RegularExpressions;
using Gs2.Core.Model;
using Gs2.Util.LitJson;
#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2Formation.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class PropertyFormModel : IComparable
	{
        public string PropertyFormModelId { set; get; }
        public string Name { set; get; }
        public string Metadata { set; get; }
        public Gs2.Gs2Formation.Model.SlotModel[] Slots { set; get; }
        public string EnableUniquePropertyId { set; get; }
        public string UniquePropertyIdRegex { set; get; }
        public PropertyFormModel WithPropertyFormModelId(string propertyFormModelId) {
            this.PropertyFormModelId = propertyFormModelId;
            return this;
        }
        public PropertyFormModel WithName(string name) {
            this.Name = name;
            return this;
        }
        public PropertyFormModel WithMetadata(string metadata) {
            this.Metadata = metadata;
            return this;
        }
        public PropertyFormModel WithSlots(Gs2.Gs2Formation.Model.SlotModel[] slots) {
            this.Slots = slots;
            return this;
        }
        public PropertyFormModel WithEnableUniquePropertyId(string enableUniquePropertyId) {
            this.EnableUniquePropertyId = enableUniquePropertyId;
            return this;
        }
        public PropertyFormModel WithUniquePropertyIdRegex(string uniquePropertyIdRegex) {
            this.UniquePropertyIdRegex = uniquePropertyIdRegex;
            return this;
        }

        private static System.Text.RegularExpressions.Regex _regionRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):formation:(?<namespaceName>.+):model:propertyForm:(?<propertyFormModelName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetRegionFromGrn(
            string grn
        )
        {
            var match = _regionRegex.Match(grn);
            if (!match.Success || !match.Groups["region"].Success)
            {
                return null;
            }
            return match.Groups["region"].Value;
        }

        private static System.Text.RegularExpressions.Regex _ownerIdRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):formation:(?<namespaceName>.+):model:propertyForm:(?<propertyFormModelName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetOwnerIdFromGrn(
            string grn
        )
        {
            var match = _ownerIdRegex.Match(grn);
            if (!match.Success || !match.Groups["ownerId"].Success)
            {
                return null;
            }
            return match.Groups["ownerId"].Value;
        }

        private static System.Text.RegularExpressions.Regex _namespaceNameRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):formation:(?<namespaceName>.+):model:propertyForm:(?<propertyFormModelName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetNamespaceNameFromGrn(
            string grn
        )
        {
            var match = _namespaceNameRegex.Match(grn);
            if (!match.Success || !match.Groups["namespaceName"].Success)
            {
                return null;
            }
            return match.Groups["namespaceName"].Value;
        }

        private static System.Text.RegularExpressions.Regex _propertyFormModelNameRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):formation:(?<namespaceName>.+):model:propertyForm:(?<propertyFormModelName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetPropertyFormModelNameFromGrn(
            string grn
        )
        {
            var match = _propertyFormModelNameRegex.Match(grn);
            if (!match.Success || !match.Groups["propertyFormModelName"].Success)
            {
                return null;
            }
            return match.Groups["propertyFormModelName"].Value;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static PropertyFormModel FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new PropertyFormModel()
                .WithPropertyFormModelId(!data.Keys.Contains("propertyFormModelId") || data["propertyFormModelId"] == null ? null : data["propertyFormModelId"].ToString())
                .WithName(!data.Keys.Contains("name") || data["name"] == null ? null : data["name"].ToString())
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : data["metadata"].ToString())
                .WithSlots(!data.Keys.Contains("slots") || data["slots"] == null || !data["slots"].IsArray ? null : data["slots"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2Formation.Model.SlotModel.FromJson(v);
                }).ToArray())
                .WithEnableUniquePropertyId(!data.Keys.Contains("enableUniquePropertyId") || data["enableUniquePropertyId"] == null ? null : data["enableUniquePropertyId"].ToString())
                .WithUniquePropertyIdRegex(!data.Keys.Contains("uniquePropertyIdRegex") || data["uniquePropertyIdRegex"] == null ? null : data["uniquePropertyIdRegex"].ToString());
        }

        public JsonData ToJson()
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
                ["propertyFormModelId"] = PropertyFormModelId,
                ["name"] = Name,
                ["metadata"] = Metadata,
                ["slots"] = slotsJsonData,
                ["enableUniquePropertyId"] = EnableUniquePropertyId,
                ["uniquePropertyIdRegex"] = UniquePropertyIdRegex,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (PropertyFormModelId != null) {
                writer.WritePropertyName("propertyFormModelId");
                writer.Write(PropertyFormModelId.ToString());
            }
            if (Name != null) {
                writer.WritePropertyName("name");
                writer.Write(Name.ToString());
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

        public int CompareTo(object obj)
        {
            var other = obj as PropertyFormModel;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type PropertyFormModel.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(PropertyFormModelId, other.PropertyFormModelId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Name, other.Name);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Metadata, other.Metadata);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.CompareArray(Slots, other.Slots);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(EnableUniquePropertyId, other.EnableUniquePropertyId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(UniquePropertyIdRegex, other.UniquePropertyIdRegex);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                if (PropertyFormModelId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("propertyFormModel", "formation.propertyFormModel.propertyFormModelId.error.tooLong"),
                    });
                }
            }
            {
                if (Name.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("propertyFormModel", "formation.propertyFormModel.name.error.tooLong"),
                    });
                }
            }
            {
                if (Metadata.Length > 2048) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("propertyFormModel", "formation.propertyFormModel.metadata.error.tooLong"),
                    });
                }
            }
            {
                if (Slots.Length < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("propertyFormModel", "formation.propertyFormModel.slots.error.tooFew"),
                    });
                }
                if (Slots.Length > 10) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("propertyFormModel", "formation.propertyFormModel.slots.error.tooMany"),
                    });
                }
            }
            {
                switch (EnableUniquePropertyId) {
                    case "enable":
                    case "disable":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("propertyFormModel", "formation.propertyFormModel.enableUniquePropertyId.error.invalid"),
                        });
                }
            }
            {
                if (UniquePropertyIdRegex.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("propertyFormModel", "formation.propertyFormModel.uniquePropertyIdRegex.error.tooLong"),
                    });
                }
            }
        }

        public object Clone() {
            return new PropertyFormModel {
                PropertyFormModelId = PropertyFormModelId,
                Name = Name,
                Metadata = Metadata,
                Slots = Slots?.Clone() as Gs2.Gs2Formation.Model.SlotModel[],
                EnableUniquePropertyId = EnableUniquePropertyId,
                UniquePropertyIdRegex = UniquePropertyIdRegex,
            };
        }
    }
}