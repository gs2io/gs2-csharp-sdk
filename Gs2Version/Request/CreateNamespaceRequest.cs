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
	public class CreateNamespaceRequest : Gs2Request<CreateNamespaceRequest>
	{
         public string Name { set; get; } = null!;
         public string Description { set; get; } = null!;
        [Obsolete("This method is deprecated")]
         public Gs2.Gs2Version.Model.TransactionSetting TransactionSetting { set; get; } = null!;
         public Gs2.Gs2Version.Model.TransactionSettingV2 TransactionSettingV2 { set; get; } = null!;
         public string AssumeUserId { set; get; } = null!;
         public bool? EnforceOnAllRequests { set; get; } = null!;
         public string EnforcementExemptSecurityPolicyId { set; get; } = null!;
         public Gs2.Gs2Version.Model.ScriptSetting AcceptVersionScript { set; get; } = null!;
         public string CheckVersionTriggerScriptId { set; get; } = null!;
         public Gs2.Gs2Version.Model.LogSetting LogSetting { set; get; } = null!;
        public CreateNamespaceRequest WithName(string name) {
            this.Name = name;
            return this;
        }
        public CreateNamespaceRequest WithDescription(string description) {
            this.Description = description;
            return this;
        }
        [Obsolete("This method is deprecated")]
        public CreateNamespaceRequest WithTransactionSetting(Gs2.Gs2Version.Model.TransactionSetting transactionSetting) {
            this.TransactionSetting = transactionSetting;
            return this;
        }
        public CreateNamespaceRequest WithTransactionSettingV2(Gs2.Gs2Version.Model.TransactionSettingV2 transactionSettingV2) {
            this.TransactionSettingV2 = transactionSettingV2;
            return this;
        }
        public CreateNamespaceRequest WithAssumeUserId(string assumeUserId) {
            this.AssumeUserId = assumeUserId;
            return this;
        }
        public CreateNamespaceRequest WithEnforceOnAllRequests(bool? enforceOnAllRequests) {
            this.EnforceOnAllRequests = enforceOnAllRequests;
            return this;
        }
        public CreateNamespaceRequest WithEnforcementExemptSecurityPolicyId(string enforcementExemptSecurityPolicyId) {
            this.EnforcementExemptSecurityPolicyId = enforcementExemptSecurityPolicyId;
            return this;
        }
        public CreateNamespaceRequest WithAcceptVersionScript(Gs2.Gs2Version.Model.ScriptSetting acceptVersionScript) {
            this.AcceptVersionScript = acceptVersionScript;
            return this;
        }
        public CreateNamespaceRequest WithCheckVersionTriggerScriptId(string checkVersionTriggerScriptId) {
            this.CheckVersionTriggerScriptId = checkVersionTriggerScriptId;
            return this;
        }
        public CreateNamespaceRequest WithLogSetting(Gs2.Gs2Version.Model.LogSetting logSetting) {
            this.LogSetting = logSetting;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static CreateNamespaceRequest FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new CreateNamespaceRequest()
                .WithName(!data.Keys.Contains("name") || data["name"] == null ? null : data["name"].ToString())
                .WithDescription(!data.Keys.Contains("description") || data["description"] == null ? null : data["description"].ToString())
                .WithTransactionSettingV2(!data.Keys.Contains("transactionSettingV2") || data["transactionSettingV2"] == null ? null : Gs2.Gs2Version.Model.TransactionSettingV2.FromJson(data["transactionSettingV2"]))
                .WithAssumeUserId(!data.Keys.Contains("assumeUserId") || data["assumeUserId"] == null ? null : data["assumeUserId"].ToString())
                .WithEnforceOnAllRequests(!data.Keys.Contains("enforceOnAllRequests") || data["enforceOnAllRequests"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableBool(data["enforceOnAllRequests"].ToString()))
                .WithEnforcementExemptSecurityPolicyId(!data.Keys.Contains("enforcementExemptSecurityPolicyId") || data["enforcementExemptSecurityPolicyId"] == null ? null : data["enforcementExemptSecurityPolicyId"].ToString())
                .WithAcceptVersionScript(!data.Keys.Contains("acceptVersionScript") || data["acceptVersionScript"] == null ? null : Gs2.Gs2Version.Model.ScriptSetting.FromJson(data["acceptVersionScript"]))
                .WithCheckVersionTriggerScriptId(!data.Keys.Contains("checkVersionTriggerScriptId") || data["checkVersionTriggerScriptId"] == null ? null : data["checkVersionTriggerScriptId"].ToString())
                .WithLogSetting(!data.Keys.Contains("logSetting") || data["logSetting"] == null ? null : Gs2.Gs2Version.Model.LogSetting.FromJson(data["logSetting"]));
        }

        public override JsonData ToJson()
        {
            return new JsonData {
                ["name"] = Name,
                ["description"] = Description,
                ["transactionSettingV2"] = TransactionSettingV2?.ToJson(),
                ["assumeUserId"] = AssumeUserId,
                ["enforceOnAllRequests"] = EnforceOnAllRequests,
                ["enforcementExemptSecurityPolicyId"] = EnforcementExemptSecurityPolicyId,
                ["acceptVersionScript"] = AcceptVersionScript?.ToJson(),
                ["checkVersionTriggerScriptId"] = CheckVersionTriggerScriptId,
                ["logSetting"] = LogSetting?.ToJson(),
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (Name != null) {
                writer.WritePropertyName("name");
                writer.Write(Name.ToString());
            }
            if (Description != null) {
                writer.WritePropertyName("description");
                writer.Write(Description.ToString());
            }
            if (TransactionSetting != null) {
                TransactionSetting.WriteJson(writer);
            }
            if (TransactionSettingV2 != null) {
                TransactionSettingV2.WriteJson(writer);
            }
            if (AssumeUserId != null) {
                writer.WritePropertyName("assumeUserId");
                writer.Write(AssumeUserId.ToString());
            }
            if (EnforceOnAllRequests != null) {
                writer.WritePropertyName("enforceOnAllRequests");
                writer.Write(bool.Parse(EnforceOnAllRequests.ToString()));
            }
            if (EnforcementExemptSecurityPolicyId != null) {
                writer.WritePropertyName("enforcementExemptSecurityPolicyId");
                writer.Write(EnforcementExemptSecurityPolicyId.ToString());
            }
            if (AcceptVersionScript != null) {
                AcceptVersionScript.WriteJson(writer);
            }
            if (CheckVersionTriggerScriptId != null) {
                writer.WritePropertyName("checkVersionTriggerScriptId");
                writer.Write(CheckVersionTriggerScriptId.ToString());
            }
            if (LogSetting != null) {
                LogSetting.WriteJson(writer);
            }
            writer.WriteObjectEnd();
        }

        public override string UniqueKey() {
            var key = "";
            key += Name + ":";
            key += Description + ":";
            key += TransactionSettingV2 + ":";
            key += AssumeUserId + ":";
            key += EnforceOnAllRequests + ":";
            key += EnforcementExemptSecurityPolicyId + ":";
            key += AcceptVersionScript + ":";
            key += CheckVersionTriggerScriptId + ":";
            key += LogSetting + ":";
            return key;
        }
    }
}