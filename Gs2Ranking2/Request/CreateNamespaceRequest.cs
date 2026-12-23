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
using Gs2.Gs2Ranking2.Model;
using Gs2.Util.LitJson;

#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2Ranking2.Request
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
         public Gs2.Gs2Ranking2.Model.TransactionSetting TransactionSetting { set; get; } = null!;
         public Gs2.Gs2Ranking2.Model.TransactionSettingV2 TransactionSettingV2 { set; get; } = null!;
         public Gs2.Gs2Ranking2.Model.ScriptSetting PutGlobalRankingScoreScript { set; get; } = null!;
         public Gs2.Gs2Ranking2.Model.ScriptSetting PutClusterRankingScoreScript { set; get; } = null!;
         public Gs2.Gs2Ranking2.Model.ScriptSetting PutSubscribeRankingScoreScript { set; get; } = null!;
         public Gs2.Gs2Ranking2.Model.LogSetting LogSetting { set; get; } = null!;
        public CreateNamespaceRequest WithName(string name) {
            this.Name = name;
            return this;
        }
        public CreateNamespaceRequest WithDescription(string description) {
            this.Description = description;
            return this;
        }
        [Obsolete("This method is deprecated")]
        public CreateNamespaceRequest WithTransactionSetting(Gs2.Gs2Ranking2.Model.TransactionSetting transactionSetting) {
            this.TransactionSetting = transactionSetting;
            return this;
        }
        public CreateNamespaceRequest WithTransactionSettingV2(Gs2.Gs2Ranking2.Model.TransactionSettingV2 transactionSettingV2) {
            this.TransactionSettingV2 = transactionSettingV2;
            return this;
        }
        public CreateNamespaceRequest WithPutGlobalRankingScoreScript(Gs2.Gs2Ranking2.Model.ScriptSetting putGlobalRankingScoreScript) {
            this.PutGlobalRankingScoreScript = putGlobalRankingScoreScript;
            return this;
        }
        public CreateNamespaceRequest WithPutClusterRankingScoreScript(Gs2.Gs2Ranking2.Model.ScriptSetting putClusterRankingScoreScript) {
            this.PutClusterRankingScoreScript = putClusterRankingScoreScript;
            return this;
        }
        public CreateNamespaceRequest WithPutSubscribeRankingScoreScript(Gs2.Gs2Ranking2.Model.ScriptSetting putSubscribeRankingScoreScript) {
            this.PutSubscribeRankingScoreScript = putSubscribeRankingScoreScript;
            return this;
        }
        public CreateNamespaceRequest WithLogSetting(Gs2.Gs2Ranking2.Model.LogSetting logSetting) {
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
                .WithTransactionSettingV2(!data.Keys.Contains("transactionSettingV2") || data["transactionSettingV2"] == null ? null : Gs2.Gs2Ranking2.Model.TransactionSettingV2.FromJson(data["transactionSettingV2"]))
                .WithPutGlobalRankingScoreScript(!data.Keys.Contains("putGlobalRankingScoreScript") || data["putGlobalRankingScoreScript"] == null ? null : Gs2.Gs2Ranking2.Model.ScriptSetting.FromJson(data["putGlobalRankingScoreScript"]))
                .WithPutClusterRankingScoreScript(!data.Keys.Contains("putClusterRankingScoreScript") || data["putClusterRankingScoreScript"] == null ? null : Gs2.Gs2Ranking2.Model.ScriptSetting.FromJson(data["putClusterRankingScoreScript"]))
                .WithPutSubscribeRankingScoreScript(!data.Keys.Contains("putSubscribeRankingScoreScript") || data["putSubscribeRankingScoreScript"] == null ? null : Gs2.Gs2Ranking2.Model.ScriptSetting.FromJson(data["putSubscribeRankingScoreScript"]))
                .WithLogSetting(!data.Keys.Contains("logSetting") || data["logSetting"] == null ? null : Gs2.Gs2Ranking2.Model.LogSetting.FromJson(data["logSetting"]));
        }

        public override JsonData ToJson()
        {
            return new JsonData {
                ["name"] = Name,
                ["description"] = Description,
                ["transactionSettingV2"] = TransactionSettingV2?.ToJson(),
                ["putGlobalRankingScoreScript"] = PutGlobalRankingScoreScript?.ToJson(),
                ["putClusterRankingScoreScript"] = PutClusterRankingScoreScript?.ToJson(),
                ["putSubscribeRankingScoreScript"] = PutSubscribeRankingScoreScript?.ToJson(),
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
            if (PutGlobalRankingScoreScript != null) {
                PutGlobalRankingScoreScript.WriteJson(writer);
            }
            if (PutClusterRankingScoreScript != null) {
                PutClusterRankingScoreScript.WriteJson(writer);
            }
            if (PutSubscribeRankingScoreScript != null) {
                PutSubscribeRankingScoreScript.WriteJson(writer);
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
            key += PutGlobalRankingScoreScript + ":";
            key += PutClusterRankingScoreScript + ":";
            key += PutSubscribeRankingScoreScript + ":";
            key += LogSetting + ":";
            return key;
        }
    }
}