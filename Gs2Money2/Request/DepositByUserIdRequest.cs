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
using Gs2.Gs2Money2.Model;
using Gs2.Util.LitJson;

#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2Money2.Request
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	public class DepositByUserIdRequest : Gs2Request<DepositByUserIdRequest>
	{
         public string NamespaceName { set; get; } = null!;
         public string UserId { set; get; } = null!;
         public int? Slot { set; get; } = null!;
         public Gs2.Gs2Money2.Model.DepositTransaction[] DepositTransactions { set; get; } = null!;
         public bool? IgnoreBuff { set; get; } = null!;
         public string TimeOffsetToken { set; get; } = null!;
        public string DuplicationAvoider { set; get; } = null!;
        public DepositByUserIdRequest WithNamespaceName(string namespaceName) {
            this.NamespaceName = namespaceName;
            return this;
        }
        public DepositByUserIdRequest WithUserId(string userId) {
            this.UserId = userId;
            return this;
        }
        public DepositByUserIdRequest WithSlot(int? slot) {
            this.Slot = slot;
            return this;
        }
        public DepositByUserIdRequest WithDepositTransactions(Gs2.Gs2Money2.Model.DepositTransaction[] depositTransactions) {
            this.DepositTransactions = depositTransactions;
            return this;
        }
        public DepositByUserIdRequest WithIgnoreBuff(bool? ignoreBuff) {
            this.IgnoreBuff = ignoreBuff;
            return this;
        }
        public DepositByUserIdRequest WithTimeOffsetToken(string timeOffsetToken) {
            this.TimeOffsetToken = timeOffsetToken;
            return this;
        }

        public DepositByUserIdRequest WithDuplicationAvoider(string duplicationAvoider) {
            this.DuplicationAvoider = duplicationAvoider;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static DepositByUserIdRequest FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new DepositByUserIdRequest()
                .WithNamespaceName(!data.Keys.Contains("namespaceName") || data["namespaceName"] == null ? null : data["namespaceName"].ToString())
                .WithUserId(!data.Keys.Contains("userId") || data["userId"] == null ? null : data["userId"].ToString())
                .WithSlot(!data.Keys.Contains("slot") || data["slot"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["slot"].ToString()))
                .WithDepositTransactions(!data.Keys.Contains("depositTransactions") || data["depositTransactions"] == null || !data["depositTransactions"].IsArray ? null : data["depositTransactions"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2Money2.Model.DepositTransaction.FromJson(v);
                }).ToArray())
                .WithIgnoreBuff(!data.Keys.Contains("ignoreBuff") || data["ignoreBuff"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableBool(data["ignoreBuff"].ToString()))
                .WithTimeOffsetToken(!data.Keys.Contains("timeOffsetToken") || data["timeOffsetToken"] == null ? null : data["timeOffsetToken"].ToString());
        }

        public override JsonData ToJson()
        {
            JsonData depositTransactionsJsonData = null;
            if (DepositTransactions != null && DepositTransactions.Length > 0)
            {
                depositTransactionsJsonData = new JsonData();
                foreach (var depositTransaction in DepositTransactions)
                {
                    depositTransactionsJsonData.Add(depositTransaction.ToJson());
                }
            }
            return new JsonData {
                ["namespaceName"] = NamespaceName,
                ["userId"] = UserId,
                ["slot"] = Slot,
                ["depositTransactions"] = depositTransactionsJsonData,
                ["ignoreBuff"] = IgnoreBuff,
                ["timeOffsetToken"] = TimeOffsetToken,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (NamespaceName != null) {
                writer.WritePropertyName("namespaceName");
                writer.Write(NamespaceName.ToString());
            }
            if (UserId != null) {
                writer.WritePropertyName("userId");
                writer.Write(UserId.ToString());
            }
            if (Slot != null) {
                writer.WritePropertyName("slot");
                writer.Write((Slot.ToString().Contains(".") ? (int)double.Parse(Slot.ToString()) : int.Parse(Slot.ToString())));
            }
            if (DepositTransactions != null) {
                writer.WritePropertyName("depositTransactions");
                writer.WriteArrayStart();
                foreach (var depositTransaction in DepositTransactions)
                {
                    if (depositTransaction != null) {
                        depositTransaction.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            if (IgnoreBuff != null) {
                writer.WritePropertyName("ignoreBuff");
                writer.Write(bool.Parse(IgnoreBuff.ToString()));
            }
            if (TimeOffsetToken != null) {
                writer.WritePropertyName("timeOffsetToken");
                writer.Write(TimeOffsetToken.ToString());
            }
            writer.WriteObjectEnd();
        }

        public override string UniqueKey() {
            var key = "";
            key += NamespaceName + ":";
            key += UserId + ":";
            key += Slot + ":";
            key += DepositTransactions + ":";
            key += IgnoreBuff + ":";
            key += TimeOffsetToken + ":";
            return key;
        }
    }
}