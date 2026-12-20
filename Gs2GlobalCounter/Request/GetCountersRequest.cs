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
using Gs2.Gs2GlobalCounter.Model;
using Gs2.Util.LitJson;

#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2GlobalCounter.Request
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	public class GetCountersRequest : Gs2Request<GetCountersRequest>
	{
         public string NamespaceName { set; get; } = null!;
         public string CounterName { set; get; } = null!;
         public string[] TargetIds { set; get; } = null!;
         public long? Season { set; get; } = null!;
        public GetCountersRequest WithNamespaceName(string namespaceName) {
            this.NamespaceName = namespaceName;
            return this;
        }
        public GetCountersRequest WithCounterName(string counterName) {
            this.CounterName = counterName;
            return this;
        }
        public GetCountersRequest WithTargetIds(string[] targetIds) {
            this.TargetIds = targetIds;
            return this;
        }
        public GetCountersRequest WithSeason(long? season) {
            this.Season = season;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static GetCountersRequest FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new GetCountersRequest()
                .WithNamespaceName(!data.Keys.Contains("namespaceName") || data["namespaceName"] == null ? null : data["namespaceName"].ToString())
                .WithCounterName(!data.Keys.Contains("counterName") || data["counterName"] == null ? null : data["counterName"].ToString())
                .WithTargetIds(!data.Keys.Contains("targetIds") || data["targetIds"] == null || !data["targetIds"].IsArray ? null : data["targetIds"].Cast<JsonData>().Select(v => {
                    return v.ToString();
                }).ToArray())
                .WithSeason(!data.Keys.Contains("season") || data["season"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["season"].ToString()));
        }

        public override JsonData ToJson()
        {
            JsonData targetIdsJsonData = null;
            if (TargetIds != null && TargetIds.Length > 0)
            {
                targetIdsJsonData = new JsonData();
                foreach (var targetId in TargetIds)
                {
                    targetIdsJsonData.Add(targetId);
                }
            }
            return new JsonData {
                ["namespaceName"] = NamespaceName,
                ["counterName"] = CounterName,
                ["targetIds"] = targetIdsJsonData,
                ["season"] = Season,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (NamespaceName != null) {
                writer.WritePropertyName("namespaceName");
                writer.Write(NamespaceName.ToString());
            }
            if (CounterName != null) {
                writer.WritePropertyName("counterName");
                writer.Write(CounterName.ToString());
            }
            if (TargetIds != null) {
                writer.WritePropertyName("targetIds");
                writer.WriteArrayStart();
                foreach (var targetId in TargetIds)
                {
                    writer.Write(targetId.ToString());
                }
                writer.WriteArrayEnd();
            }
            if (Season != null) {
                writer.WritePropertyName("season");
                writer.Write((Season.ToString().Contains(".") ? (long)double.Parse(Season.ToString()) : long.Parse(Season.ToString())));
            }
            writer.WriteObjectEnd();
        }

        public override string UniqueKey() {
            var key = "";
            key += NamespaceName + ":";
            key += CounterName + ":";
            key += TargetIds + ":";
            key += Season + ":";
            return key;
        }
    }
}