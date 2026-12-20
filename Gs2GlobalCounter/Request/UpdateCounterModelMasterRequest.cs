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
	public class UpdateCounterModelMasterRequest : Gs2Request<UpdateCounterModelMasterRequest>
	{
         public string NamespaceName { set; get; } = null!;
         public string CounterName { set; get; } = null!;
         public string Description { set; get; } = null!;
         public string Metadata { set; get; } = null!;
         public long? PerUserLimit { set; get; } = null!;
         public string ScheduleEventId { set; get; } = null!;
         public int? MinimumShardCount { set; get; } = null!;
         public Gs2.Gs2GlobalCounter.Model.CounterReward[] Rewards { set; get; } = null!;
        public UpdateCounterModelMasterRequest WithNamespaceName(string namespaceName) {
            this.NamespaceName = namespaceName;
            return this;
        }
        public UpdateCounterModelMasterRequest WithCounterName(string counterName) {
            this.CounterName = counterName;
            return this;
        }
        public UpdateCounterModelMasterRequest WithDescription(string description) {
            this.Description = description;
            return this;
        }
        public UpdateCounterModelMasterRequest WithMetadata(string metadata) {
            this.Metadata = metadata;
            return this;
        }
        public UpdateCounterModelMasterRequest WithPerUserLimit(long? perUserLimit) {
            this.PerUserLimit = perUserLimit;
            return this;
        }
        public UpdateCounterModelMasterRequest WithScheduleEventId(string scheduleEventId) {
            this.ScheduleEventId = scheduleEventId;
            return this;
        }
        public UpdateCounterModelMasterRequest WithMinimumShardCount(int? minimumShardCount) {
            this.MinimumShardCount = minimumShardCount;
            return this;
        }
        public UpdateCounterModelMasterRequest WithRewards(Gs2.Gs2GlobalCounter.Model.CounterReward[] rewards) {
            this.Rewards = rewards;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static UpdateCounterModelMasterRequest FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new UpdateCounterModelMasterRequest()
                .WithNamespaceName(!data.Keys.Contains("namespaceName") || data["namespaceName"] == null ? null : data["namespaceName"].ToString())
                .WithCounterName(!data.Keys.Contains("counterName") || data["counterName"] == null ? null : data["counterName"].ToString())
                .WithDescription(!data.Keys.Contains("description") || data["description"] == null ? null : data["description"].ToString())
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : data["metadata"].ToString())
                .WithPerUserLimit(!data.Keys.Contains("perUserLimit") || data["perUserLimit"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["perUserLimit"].ToString()))
                .WithScheduleEventId(!data.Keys.Contains("scheduleEventId") || data["scheduleEventId"] == null ? null : data["scheduleEventId"].ToString())
                .WithMinimumShardCount(!data.Keys.Contains("minimumShardCount") || data["minimumShardCount"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["minimumShardCount"].ToString()))
                .WithRewards(!data.Keys.Contains("rewards") || data["rewards"] == null || !data["rewards"].IsArray ? null : data["rewards"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2GlobalCounter.Model.CounterReward.FromJson(v);
                }).ToArray());
        }

        public override JsonData ToJson()
        {
            JsonData rewardsJsonData = null;
            if (Rewards != null && Rewards.Length > 0)
            {
                rewardsJsonData = new JsonData();
                foreach (var reward in Rewards)
                {
                    rewardsJsonData.Add(reward.ToJson());
                }
            }
            return new JsonData {
                ["namespaceName"] = NamespaceName,
                ["counterName"] = CounterName,
                ["description"] = Description,
                ["metadata"] = Metadata,
                ["perUserLimit"] = PerUserLimit,
                ["scheduleEventId"] = ScheduleEventId,
                ["minimumShardCount"] = MinimumShardCount,
                ["rewards"] = rewardsJsonData,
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
            if (Description != null) {
                writer.WritePropertyName("description");
                writer.Write(Description.ToString());
            }
            if (Metadata != null) {
                writer.WritePropertyName("metadata");
                writer.Write(Metadata.ToString());
            }
            if (PerUserLimit != null) {
                writer.WritePropertyName("perUserLimit");
                writer.Write((PerUserLimit.ToString().Contains(".") ? (long)double.Parse(PerUserLimit.ToString()) : long.Parse(PerUserLimit.ToString())));
            }
            if (ScheduleEventId != null) {
                writer.WritePropertyName("scheduleEventId");
                writer.Write(ScheduleEventId.ToString());
            }
            if (MinimumShardCount != null) {
                writer.WritePropertyName("minimumShardCount");
                writer.Write((MinimumShardCount.ToString().Contains(".") ? (int)double.Parse(MinimumShardCount.ToString()) : int.Parse(MinimumShardCount.ToString())));
            }
            if (Rewards != null) {
                writer.WritePropertyName("rewards");
                writer.WriteArrayStart();
                foreach (var reward in Rewards)
                {
                    if (reward != null) {
                        reward.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            writer.WriteObjectEnd();
        }

        public override string UniqueKey() {
            var key = "";
            key += NamespaceName + ":";
            key += CounterName + ":";
            key += Description + ":";
            key += Metadata + ":";
            key += PerUserLimit + ":";
            key += ScheduleEventId + ":";
            key += MinimumShardCount + ":";
            key += Rewards + ":";
            return key;
        }
    }
}