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
using Gs2.Gs2Version.Model;
using Gs2.Util.LitJson;

#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2Version.Request
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	public class UpdateMaintenanceModelMasterRequest : Gs2Request<UpdateMaintenanceModelMasterRequest>
	{
         public string NamespaceName { set; get; } = null!;
         public string MaintenanceName { set; get; } = null!;
         public string Description { set; get; } = null!;
         public string Metadata { set; get; } = null!;
         public string ScheduleEventId { set; get; } = null!;
         public string DenySecurityPolicyId { set; get; } = null!;
         public string[] AllowUserIds { set; get; } = null!;
        public UpdateMaintenanceModelMasterRequest WithNamespaceName(string namespaceName) {
            this.NamespaceName = namespaceName;
            return this;
        }
        public UpdateMaintenanceModelMasterRequest WithMaintenanceName(string maintenanceName) {
            this.MaintenanceName = maintenanceName;
            return this;
        }
        public UpdateMaintenanceModelMasterRequest WithDescription(string description) {
            this.Description = description;
            return this;
        }
        public UpdateMaintenanceModelMasterRequest WithMetadata(string metadata) {
            this.Metadata = metadata;
            return this;
        }
        public UpdateMaintenanceModelMasterRequest WithScheduleEventId(string scheduleEventId) {
            this.ScheduleEventId = scheduleEventId;
            return this;
        }
        public UpdateMaintenanceModelMasterRequest WithDenySecurityPolicyId(string denySecurityPolicyId) {
            this.DenySecurityPolicyId = denySecurityPolicyId;
            return this;
        }
        public UpdateMaintenanceModelMasterRequest WithAllowUserIds(string[] allowUserIds) {
            this.AllowUserIds = allowUserIds;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static UpdateMaintenanceModelMasterRequest FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new UpdateMaintenanceModelMasterRequest()
                .WithNamespaceName(!data.Keys.Contains("namespaceName") || data["namespaceName"] == null ? null : data["namespaceName"].ToString())
                .WithMaintenanceName(!data.Keys.Contains("maintenanceName") || data["maintenanceName"] == null ? null : data["maintenanceName"].ToString())
                .WithDescription(!data.Keys.Contains("description") || data["description"] == null ? null : data["description"].ToString())
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : data["metadata"].ToString())
                .WithScheduleEventId(!data.Keys.Contains("scheduleEventId") || data["scheduleEventId"] == null ? null : data["scheduleEventId"].ToString())
                .WithDenySecurityPolicyId(!data.Keys.Contains("denySecurityPolicyId") || data["denySecurityPolicyId"] == null ? null : data["denySecurityPolicyId"].ToString())
                .WithAllowUserIds(!data.Keys.Contains("allowUserIds") || data["allowUserIds"] == null || !data["allowUserIds"].IsArray ? null : data["allowUserIds"].Cast<JsonData>().Select(v => {
                    return v.ToString();
                }).ToArray());
        }

        public override JsonData ToJson()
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
                ["namespaceName"] = NamespaceName,
                ["maintenanceName"] = MaintenanceName,
                ["description"] = Description,
                ["metadata"] = Metadata,
                ["scheduleEventId"] = ScheduleEventId,
                ["denySecurityPolicyId"] = DenySecurityPolicyId,
                ["allowUserIds"] = allowUserIdsJsonData,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (NamespaceName != null) {
                writer.WritePropertyName("namespaceName");
                writer.Write(NamespaceName.ToString());
            }
            if (MaintenanceName != null) {
                writer.WritePropertyName("maintenanceName");
                writer.Write(MaintenanceName.ToString());
            }
            if (Description != null) {
                writer.WritePropertyName("description");
                writer.Write(Description.ToString());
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
                    writer.Write(allowUserId.ToString());
                }
                writer.WriteArrayEnd();
            }
            writer.WriteObjectEnd();
        }

        public override string UniqueKey() {
            var key = "";
            key += NamespaceName + ":";
            key += MaintenanceName + ":";
            key += Description + ":";
            key += Metadata + ":";
            key += ScheduleEventId + ":";
            key += DenySecurityPolicyId + ":";
            key += AllowUserIds + ":";
            return key;
        }
    }
}