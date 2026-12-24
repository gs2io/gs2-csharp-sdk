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

namespace Gs2.Gs2Account.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class RevocationSetting : IComparable
	{
        public bool? RevokeOnDeleteTakeOver { set; get; }
        public bool? RevokeOnDeleteAccount { set; get; }
        public RevocationSetting WithRevokeOnDeleteTakeOver(bool? revokeOnDeleteTakeOver) {
            this.RevokeOnDeleteTakeOver = revokeOnDeleteTakeOver;
            return this;
        }
        public RevocationSetting WithRevokeOnDeleteAccount(bool? revokeOnDeleteAccount) {
            this.RevokeOnDeleteAccount = revokeOnDeleteAccount;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static RevocationSetting FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new RevocationSetting()
                .WithRevokeOnDeleteTakeOver(!data.Keys.Contains("revokeOnDeleteTakeOver") || data["revokeOnDeleteTakeOver"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableBool(data["revokeOnDeleteTakeOver"].ToString()))
                .WithRevokeOnDeleteAccount(!data.Keys.Contains("revokeOnDeleteAccount") || data["revokeOnDeleteAccount"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableBool(data["revokeOnDeleteAccount"].ToString()));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["revokeOnDeleteTakeOver"] = RevokeOnDeleteTakeOver,
                ["revokeOnDeleteAccount"] = RevokeOnDeleteAccount,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (RevokeOnDeleteTakeOver != null) {
                writer.WritePropertyName("revokeOnDeleteTakeOver");
                writer.Write(bool.Parse(RevokeOnDeleteTakeOver.ToString()));
            }
            if (RevokeOnDeleteAccount != null) {
                writer.WritePropertyName("revokeOnDeleteAccount");
                writer.Write(bool.Parse(RevokeOnDeleteAccount.ToString()));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as RevocationSetting;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type RevocationSetting.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(RevokeOnDeleteTakeOver, other.RevokeOnDeleteTakeOver);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(RevokeOnDeleteAccount, other.RevokeOnDeleteAccount);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
            }
            {
            }
        }

        public object Clone() {
            return new RevocationSetting {
                RevokeOnDeleteTakeOver = RevokeOnDeleteTakeOver,
                RevokeOnDeleteAccount = RevokeOnDeleteAccount,
            };
        }
    }
}