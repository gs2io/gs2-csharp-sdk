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
using Gs2.Gs2Account.Model;
using Gs2.Util.LitJson;

#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2Account.Request
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	public class UpdateTakeOverOpenIdConnectRequest : Gs2Request<UpdateTakeOverOpenIdConnectRequest>
	{
         public string NamespaceName { set; get; } = null!;
         public string AccessToken { set; get; } = null!;
         public int? Type { set; get; } = null!;
         public string IdToken { set; get; } = null!;
         public string AuthorizationCode { set; get; } = null!;
        public string DuplicationAvoider { set; get; } = null!;
        public UpdateTakeOverOpenIdConnectRequest WithNamespaceName(string namespaceName) {
            this.NamespaceName = namespaceName;
            return this;
        }
        public UpdateTakeOverOpenIdConnectRequest WithAccessToken(string accessToken) {
            this.AccessToken = accessToken;
            return this;
        }
        public UpdateTakeOverOpenIdConnectRequest WithType(int? type) {
            this.Type = type;
            return this;
        }
        public UpdateTakeOverOpenIdConnectRequest WithIdToken(string idToken) {
            this.IdToken = idToken;
            return this;
        }
        public UpdateTakeOverOpenIdConnectRequest WithAuthorizationCode(string authorizationCode) {
            this.AuthorizationCode = authorizationCode;
            return this;
        }

        public UpdateTakeOverOpenIdConnectRequest WithDuplicationAvoider(string duplicationAvoider) {
            this.DuplicationAvoider = duplicationAvoider;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static UpdateTakeOverOpenIdConnectRequest FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new UpdateTakeOverOpenIdConnectRequest()
                .WithNamespaceName(!data.Keys.Contains("namespaceName") || data["namespaceName"] == null ? null : data["namespaceName"].ToString())
                .WithAccessToken(!data.Keys.Contains("accessToken") || data["accessToken"] == null ? null : data["accessToken"].ToString())
                .WithType(!data.Keys.Contains("type") || data["type"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["type"].ToString()))
                .WithIdToken(!data.Keys.Contains("idToken") || data["idToken"] == null ? null : data["idToken"].ToString())
                .WithAuthorizationCode(!data.Keys.Contains("authorizationCode") || data["authorizationCode"] == null ? null : data["authorizationCode"].ToString());
        }

        public override JsonData ToJson()
        {
            return new JsonData {
                ["namespaceName"] = NamespaceName,
                ["accessToken"] = AccessToken,
                ["type"] = Type,
                ["idToken"] = IdToken,
                ["authorizationCode"] = AuthorizationCode,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (NamespaceName != null) {
                writer.WritePropertyName("namespaceName");
                writer.Write(NamespaceName.ToString());
            }
            if (AccessToken != null) {
                writer.WritePropertyName("accessToken");
                writer.Write(AccessToken.ToString());
            }
            if (Type != null) {
                writer.WritePropertyName("type");
                writer.Write((Type.ToString().Contains(".") ? (int)double.Parse(Type.ToString()) : int.Parse(Type.ToString())));
            }
            if (IdToken != null) {
                writer.WritePropertyName("idToken");
                writer.Write(IdToken.ToString());
            }
            if (AuthorizationCode != null) {
                writer.WritePropertyName("authorizationCode");
                writer.Write(AuthorizationCode.ToString());
            }
            writer.WriteObjectEnd();
        }

        public override string UniqueKey() {
            var key = "";
            key += NamespaceName + ":";
            key += AccessToken + ":";
            key += Type + ":";
            key += IdToken + ":";
            key += AuthorizationCode + ":";
            return key;
        }
    }
}