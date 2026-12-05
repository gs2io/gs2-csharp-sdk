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
using Gs2.Gs2Experience.Model;
using Gs2.Util.LitJson;

#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2Experience.Request
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	public class AddExperienceByUserIdRequest : Gs2Request<AddExperienceByUserIdRequest>
	{
         public string NamespaceName { set; get; } = null!;
         public string UserId { set; get; } = null!;
         public string ExperienceName { set; get; } = null!;
         public string PropertyId { set; get; } = null!;
         public long? ExperienceValue { set; get; } = null!;
         public bool? TruncateExperienceWhenRankUp { set; get; } = null!;
         public bool? IgnoreBuff { set; get; } = null!;
         public string TimeOffsetToken { set; get; } = null!;
        public string DuplicationAvoider { set; get; } = null!;
        public AddExperienceByUserIdRequest WithNamespaceName(string namespaceName) {
            this.NamespaceName = namespaceName;
            return this;
        }
        public AddExperienceByUserIdRequest WithUserId(string userId) {
            this.UserId = userId;
            return this;
        }
        public AddExperienceByUserIdRequest WithExperienceName(string experienceName) {
            this.ExperienceName = experienceName;
            return this;
        }
        public AddExperienceByUserIdRequest WithPropertyId(string propertyId) {
            this.PropertyId = propertyId;
            return this;
        }
        public AddExperienceByUserIdRequest WithExperienceValue(long? experienceValue) {
            this.ExperienceValue = experienceValue;
            return this;
        }
        public AddExperienceByUserIdRequest WithTruncateExperienceWhenRankUp(bool? truncateExperienceWhenRankUp) {
            this.TruncateExperienceWhenRankUp = truncateExperienceWhenRankUp;
            return this;
        }
        public AddExperienceByUserIdRequest WithIgnoreBuff(bool? ignoreBuff) {
            this.IgnoreBuff = ignoreBuff;
            return this;
        }
        public AddExperienceByUserIdRequest WithTimeOffsetToken(string timeOffsetToken) {
            this.TimeOffsetToken = timeOffsetToken;
            return this;
        }

        public AddExperienceByUserIdRequest WithDuplicationAvoider(string duplicationAvoider) {
            this.DuplicationAvoider = duplicationAvoider;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static AddExperienceByUserIdRequest FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new AddExperienceByUserIdRequest()
                .WithNamespaceName(!data.Keys.Contains("namespaceName") || data["namespaceName"] == null ? null : data["namespaceName"].ToString())
                .WithUserId(!data.Keys.Contains("userId") || data["userId"] == null ? null : data["userId"].ToString())
                .WithExperienceName(!data.Keys.Contains("experienceName") || data["experienceName"] == null ? null : data["experienceName"].ToString())
                .WithPropertyId(!data.Keys.Contains("propertyId") || data["propertyId"] == null ? null : data["propertyId"].ToString())
                .WithExperienceValue(!data.Keys.Contains("experienceValue") || data["experienceValue"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["experienceValue"].ToString()))
                .WithTruncateExperienceWhenRankUp(!data.Keys.Contains("truncateExperienceWhenRankUp") || data["truncateExperienceWhenRankUp"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableBool(data["truncateExperienceWhenRankUp"].ToString()))
                .WithIgnoreBuff(!data.Keys.Contains("ignoreBuff") || data["ignoreBuff"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableBool(data["ignoreBuff"].ToString()))
                .WithTimeOffsetToken(!data.Keys.Contains("timeOffsetToken") || data["timeOffsetToken"] == null ? null : data["timeOffsetToken"].ToString());
        }

        public override JsonData ToJson()
        {
            return new JsonData {
                ["namespaceName"] = NamespaceName,
                ["userId"] = UserId,
                ["experienceName"] = ExperienceName,
                ["propertyId"] = PropertyId,
                ["experienceValue"] = ExperienceValue,
                ["truncateExperienceWhenRankUp"] = TruncateExperienceWhenRankUp,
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
            if (ExperienceName != null) {
                writer.WritePropertyName("experienceName");
                writer.Write(ExperienceName.ToString());
            }
            if (PropertyId != null) {
                writer.WritePropertyName("propertyId");
                writer.Write(PropertyId.ToString());
            }
            if (ExperienceValue != null) {
                writer.WritePropertyName("experienceValue");
                writer.Write((ExperienceValue.ToString().Contains(".") ? (long)double.Parse(ExperienceValue.ToString()) : long.Parse(ExperienceValue.ToString())));
            }
            if (TruncateExperienceWhenRankUp != null) {
                writer.WritePropertyName("truncateExperienceWhenRankUp");
                writer.Write(bool.Parse(TruncateExperienceWhenRankUp.ToString()));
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
            key += ExperienceName + ":";
            key += PropertyId + ":";
            key += TruncateExperienceWhenRankUp + ":";
            key += IgnoreBuff + ":";
            key += TimeOffsetToken + ":";
            return key;
        }
    }
}