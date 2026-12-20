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

namespace Gs2.Gs2GlobalCounter.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class CounterModel : IComparable
	{
        public string CounterModelId { set; get; }
        public string Name { set; get; }
        public string Metadata { set; get; }
        public long? PerUserLimit { set; get; }
        public string ScheduleEventId { set; get; }
        public int? MinimumShardCount { set; get; }
        public Gs2.Gs2GlobalCounter.Model.CounterReward[] Rewards { set; get; }
        public CounterModel WithCounterModelId(string counterModelId) {
            this.CounterModelId = counterModelId;
            return this;
        }
        public CounterModel WithName(string name) {
            this.Name = name;
            return this;
        }
        public CounterModel WithMetadata(string metadata) {
            this.Metadata = metadata;
            return this;
        }
        public CounterModel WithPerUserLimit(long? perUserLimit) {
            this.PerUserLimit = perUserLimit;
            return this;
        }
        public CounterModel WithScheduleEventId(string scheduleEventId) {
            this.ScheduleEventId = scheduleEventId;
            return this;
        }
        public CounterModel WithMinimumShardCount(int? minimumShardCount) {
            this.MinimumShardCount = minimumShardCount;
            return this;
        }
        public CounterModel WithRewards(Gs2.Gs2GlobalCounter.Model.CounterReward[] rewards) {
            this.Rewards = rewards;
            return this;
        }

        private static System.Text.RegularExpressions.Regex _regionRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):model:(?<counterName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):model:(?<counterName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):model:(?<counterName>.+)",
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

        private static System.Text.RegularExpressions.Regex _counterNameRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):model:(?<counterName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetCounterNameFromGrn(
            string grn
        )
        {
            var match = _counterNameRegex.Match(grn);
            if (!match.Success || !match.Groups["counterName"].Success)
            {
                return null;
            }
            return match.Groups["counterName"].Value;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static CounterModel FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new CounterModel()
                .WithCounterModelId(!data.Keys.Contains("counterModelId") || data["counterModelId"] == null ? null : data["counterModelId"].ToString())
                .WithName(!data.Keys.Contains("name") || data["name"] == null ? null : data["name"].ToString())
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : data["metadata"].ToString())
                .WithPerUserLimit(!data.Keys.Contains("perUserLimit") || data["perUserLimit"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["perUserLimit"].ToString()))
                .WithScheduleEventId(!data.Keys.Contains("scheduleEventId") || data["scheduleEventId"] == null ? null : data["scheduleEventId"].ToString())
                .WithMinimumShardCount(!data.Keys.Contains("minimumShardCount") || data["minimumShardCount"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["minimumShardCount"].ToString()))
                .WithRewards(!data.Keys.Contains("rewards") || data["rewards"] == null || !data["rewards"].IsArray ? null : data["rewards"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2GlobalCounter.Model.CounterReward.FromJson(v);
                }).ToArray());
        }

        public JsonData ToJson()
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
                ["counterModelId"] = CounterModelId,
                ["name"] = Name,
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
            if (CounterModelId != null) {
                writer.WritePropertyName("counterModelId");
                writer.Write(CounterModelId.ToString());
            }
            if (Name != null) {
                writer.WritePropertyName("name");
                writer.Write(Name.ToString());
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

        public int CompareTo(object obj)
        {
            var other = obj as CounterModel;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type CounterModel.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(CounterModelId, other.CounterModelId);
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
            diff = ModelComparer.Compare(PerUserLimit, other.PerUserLimit);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ScheduleEventId, other.ScheduleEventId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(MinimumShardCount, other.MinimumShardCount);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.CompareArray(Rewards, other.Rewards);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                if (CounterModelId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModel", "globalCounter.counterModel.counterModelId.error.tooLong"),
                    });
                }
            }
            {
                if (Name.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModel", "globalCounter.counterModel.name.error.tooLong"),
                    });
                }
            }
            {
                if (Metadata.Length > 2048) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModel", "globalCounter.counterModel.metadata.error.tooLong"),
                    });
                }
            }
            {
                if (PerUserLimit < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModel", "globalCounter.counterModel.perUserLimit.error.invalid"),
                    });
                }
                if (PerUserLimit > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModel", "globalCounter.counterModel.perUserLimit.error.invalid"),
                    });
                }
            }
            {
                if (ScheduleEventId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModel", "globalCounter.counterModel.scheduleEventId.error.tooLong"),
                    });
                }
            }
            {
                if (MinimumShardCount < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModel", "globalCounter.counterModel.minimumShardCount.error.invalid"),
                    });
                }
                if (MinimumShardCount > 99) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModel", "globalCounter.counterModel.minimumShardCount.error.invalid"),
                    });
                }
            }
            {
                if (Rewards.Length > 100) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModel", "globalCounter.counterModel.rewards.error.tooMany"),
                    });
                }
            }
        }

        public object Clone() {
            return new CounterModel {
                CounterModelId = CounterModelId,
                Name = Name,
                Metadata = Metadata,
                PerUserLimit = PerUserLimit,
                ScheduleEventId = ScheduleEventId,
                MinimumShardCount = MinimumShardCount,
                Rewards = Rewards?.Clone() as Gs2.Gs2GlobalCounter.Model.CounterReward[],
            };
        }
    }
}