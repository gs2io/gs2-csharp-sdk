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

namespace Gs2.Gs2Version.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class MaintenanceModel : IComparable
	{
        public string MaintenanceModelId { set; get; }
        public string Name { set; get; }
        public string Metadata { set; get; }
        public string ScheduleEventId { set; get; }
        public string DenySecurityPolicyId { set; get; }
        public string[] AllowUserIds { set; get; }
        public MaintenanceModel WithMaintenanceModelId(string maintenanceModelId) {
            this.MaintenanceModelId = maintenanceModelId;
            return this;
        }
        public MaintenanceModel WithName(string name) {
            this.Name = name;
            return this;
        }
        public MaintenanceModel WithMetadata(string metadata) {
            this.Metadata = metadata;
            return this;
        }
        public MaintenanceModel WithScheduleEventId(string scheduleEventId) {
            this.ScheduleEventId = scheduleEventId;
            return this;
        }
        public MaintenanceModel WithDenySecurityPolicyId(string denySecurityPolicyId) {
            this.DenySecurityPolicyId = denySecurityPolicyId;
            return this;
        }
        public MaintenanceModel WithAllowUserIds(string[] allowUserIds) {
            this.AllowUserIds = allowUserIds;
            return this;
        }

        private static System.Text.RegularExpressions.Regex _regionRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):version:(?<namespaceName>.+):model:maintenance:(?<maintenanceName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):version:(?<namespaceName>.+):model:maintenance:(?<maintenanceName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):version:(?<namespaceName>.+):model:maintenance:(?<maintenanceName>.+)",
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

        private static System.Text.RegularExpressions.Regex _maintenanceNameRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):version:(?<namespaceName>.+):model:maintenance:(?<maintenanceName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetMaintenanceNameFromGrn(
            string grn
        )
        {
            var match = _maintenanceNameRegex.Match(grn);
            if (!match.Success || !match.Groups["maintenanceName"].Success)
            {
                return null;
            }
            return match.Groups["maintenanceName"].Value;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static MaintenanceModel FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new MaintenanceModel()
                .WithMaintenanceModelId(!data.Keys.Contains("maintenanceModelId") || data["maintenanceModelId"] == null ? null : data["maintenanceModelId"].ToString())
                .WithName(!data.Keys.Contains("name") || data["name"] == null ? null : data["name"].ToString())
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : data["metadata"].ToString())
                .WithScheduleEventId(!data.Keys.Contains("scheduleEventId") || data["scheduleEventId"] == null ? null : data["scheduleEventId"].ToString())
                .WithDenySecurityPolicyId(!data.Keys.Contains("denySecurityPolicyId") || data["denySecurityPolicyId"] == null ? null : data["denySecurityPolicyId"].ToString())
                .WithAllowUserIds(!data.Keys.Contains("allowUserIds") || data["allowUserIds"] == null || !data["allowUserIds"].IsArray ? null : data["allowUserIds"].Cast<JsonData>().Select(v => {
                    return v.ToString();
                }).ToArray());
        }

        public JsonData ToJson()
        {
            JsonData allowUserIdsJsonData = null;
            if (AllowUserIds != null && AllowUserIds.Length > 0)
            {
                allowUserIdsJsonData = new JsonData();
                foreach (var allowUserId in AllowUserIds)
                {
                    allowUserIdsJsonData.Add(allowUserId);
                }
            }
            return new JsonData {
                ["maintenanceModelId"] = MaintenanceModelId,
                ["name"] = Name,
                ["metadata"] = Metadata,
                ["scheduleEventId"] = ScheduleEventId,
                ["denySecurityPolicyId"] = DenySecurityPolicyId,
                ["allowUserIds"] = allowUserIdsJsonData,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (MaintenanceModelId != null) {
                writer.WritePropertyName("maintenanceModelId");
                writer.Write(MaintenanceModelId.ToString());
            }
            if (Name != null) {
                writer.WritePropertyName("name");
                writer.Write(Name.ToString());
            }
            if (Metadata != null) {
                writer.WritePropertyName("metadata");
                writer.Write(Metadata.ToString());
            }
            if (ScheduleEventId != null) {
                writer.WritePropertyName("scheduleEventId");
                writer.Write(ScheduleEventId.ToString());
            }
            if (DenySecurityPolicyId != null) {
                writer.WritePropertyName("denySecurityPolicyId");
                writer.Write(DenySecurityPolicyId.ToString());
            }
            if (AllowUserIds != null) {
                writer.WritePropertyName("allowUserIds");
                writer.WriteArrayStart();
                foreach (var allowUserId in AllowUserIds)
                {
                    if (allowUserId != null) {
                        writer.Write(allowUserId.ToString());
                    }
                }
                writer.WriteArrayEnd();
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as MaintenanceModel;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type MaintenanceModel.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(MaintenanceModelId, other.MaintenanceModelId);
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
            diff = ModelComparer.Compare(ScheduleEventId, other.ScheduleEventId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(DenySecurityPolicyId, other.DenySecurityPolicyId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.CompareArray(AllowUserIds, other.AllowUserIds);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                if (MaintenanceModelId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("maintenanceModel", "version.maintenanceModel.maintenanceModelId.error.tooLong"),
                    });
                }
            }
            {
                if (Name.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("maintenanceModel", "version.maintenanceModel.name.error.tooLong"),
                    });
                }
            }
            {
                if (Metadata.Length > 2048) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("maintenanceModel", "version.maintenanceModel.metadata.error.tooLong"),
                    });
                }
            }
            {
                if (ScheduleEventId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("maintenanceModel", "version.maintenanceModel.scheduleEventId.error.tooLong"),
                    });
                }
            }
            {
                if (DenySecurityPolicyId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("maintenanceModel", "version.maintenanceModel.denySecurityPolicyId.error.tooLong"),
                    });
                }
            }
            {
                if (AllowUserIds.Length > 100) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("maintenanceModel", "version.maintenanceModel.allowUserIds.error.tooMany"),
                    });
                }
            }
        }

        public object Clone() {
            return new MaintenanceModel {
                MaintenanceModelId = MaintenanceModelId,
                Name = Name,
                Metadata = Metadata,
                ScheduleEventId = ScheduleEventId,
                DenySecurityPolicyId = DenySecurityPolicyId,
                AllowUserIds = AllowUserIds?.Clone() as string[],
            };
        }
    }
}