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
	public partial class CounterModelMaster : IComparable
	{
        public string CounterModelId { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public string Metadata { set; get; }
        public long? PerUserLimit { set; get; }
        public string ScheduleEventId { set; get; }
        public int? MinimumShardCount { set; get; }
        public Gs2.Gs2GlobalCounter.Model.CounterReward[] Rewards { set; get; }
        public long? CreatedAt { set; get; }
        public long? UpdatedAt { set; get; }
        public long? Revision { set; get; }
        public CounterModelMaster WithCounterModelId(string counterModelId) {
            this.CounterModelId = counterModelId;
            return this;
        }
        public CounterModelMaster WithName(string name) {
            this.Name = name;
            return this;
        }
        public CounterModelMaster WithDescription(string description) {
            this.Description = description;
            return this;
        }
        public CounterModelMaster WithMetadata(string metadata) {
            this.Metadata = metadata;
            return this;
        }
        public CounterModelMaster WithPerUserLimit(long? perUserLimit) {
            this.PerUserLimit = perUserLimit;
            return this;
        }
        public CounterModelMaster WithScheduleEventId(string scheduleEventId) {
            this.ScheduleEventId = scheduleEventId;
            return this;
        }
        public CounterModelMaster WithMinimumShardCount(int? minimumShardCount) {
            this.MinimumShardCount = minimumShardCount;
            return this;
        }
        public CounterModelMaster WithRewards(Gs2.Gs2GlobalCounter.Model.CounterReward[] rewards) {
            this.Rewards = rewards;
            return this;
        }
        public CounterModelMaster WithCreatedAt(long? createdAt) {
            this.CreatedAt = createdAt;
            return this;
        }
        public CounterModelMaster WithUpdatedAt(long? updatedAt) {
            this.UpdatedAt = updatedAt;
            return this;
        }
        public CounterModelMaster WithRevision(long? revision) {
            this.Revision = revision;
            return this;
        }

        private static System.Text.RegularExpressions.Regex _regionRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):master:model:(?<counterName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):master:model:(?<counterName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):master:model:(?<counterName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):master:model:(?<counterName>.+)",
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
        public static CounterModelMaster FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new CounterModelMaster()
                .WithCounterModelId(!data.Keys.Contains("counterModelId") || data["counterModelId"] == null ? null : data["counterModelId"].ToString())
                .WithName(!data.Keys.Contains("name") || data["name"] == null ? null : data["name"].ToString())
                .WithDescription(!data.Keys.Contains("description") || data["description"] == null ? null : data["description"].ToString())
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : data["metadata"].ToString())
                .WithPerUserLimit(!data.Keys.Contains("perUserLimit") || data["perUserLimit"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["perUserLimit"].ToString()))
                .WithScheduleEventId(!data.Keys.Contains("scheduleEventId") || data["scheduleEventId"] == null ? null : data["scheduleEventId"].ToString())
                .WithMinimumShardCount(!data.Keys.Contains("minimumShardCount") || data["minimumShardCount"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["minimumShardCount"].ToString()))
                .WithRewards(!data.Keys.Contains("rewards") || data["rewards"] == null || !data["rewards"].IsArray ? null : data["rewards"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2GlobalCounter.Model.CounterReward.FromJson(v);
                }).ToArray())
                .WithCreatedAt(!data.Keys.Contains("createdAt") || data["createdAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["createdAt"].ToString()))
                .WithUpdatedAt(!data.Keys.Contains("updatedAt") || data["updatedAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["updatedAt"].ToString()))
                .WithRevision(!data.Keys.Contains("revision") || data["revision"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["revision"].ToString()));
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
                ["description"] = Description,
                ["metadata"] = Metadata,
                ["perUserLimit"] = PerUserLimit,
                ["scheduleEventId"] = ScheduleEventId,
                ["minimumShardCount"] = MinimumShardCount,
                ["rewards"] = rewardsJsonData,
                ["createdAt"] = CreatedAt,
                ["updatedAt"] = UpdatedAt,
                ["revision"] = Revision,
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
            if (CreatedAt != null) {
                writer.WritePropertyName("createdAt");
                writer.Write((CreatedAt.ToString().Contains(".") ? (long)double.Parse(CreatedAt.ToString()) : long.Parse(CreatedAt.ToString())));
            }
            if (UpdatedAt != null) {
                writer.WritePropertyName("updatedAt");
                writer.Write((UpdatedAt.ToString().Contains(".") ? (long)double.Parse(UpdatedAt.ToString()) : long.Parse(UpdatedAt.ToString())));
            }
            if (Revision != null) {
                writer.WritePropertyName("revision");
                writer.Write((Revision.ToString().Contains(".") ? (long)double.Parse(Revision.ToString()) : long.Parse(Revision.ToString())));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as CounterModelMaster;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type CounterModelMaster.", nameof(obj));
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
            diff = ModelComparer.Compare(Description, other.Description);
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
            diff = ModelComparer.Compare(CreatedAt, other.CreatedAt);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(UpdatedAt, other.UpdatedAt);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Revision, other.Revision);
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
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.counterModelId.error.tooLong"),
                    });
                }
            }
            {
                if (Name.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.name.error.tooLong"),
                    });
                }
            }
            {
                if (Description.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.description.error.tooLong"),
                    });
                }
            }
            {
                if (Metadata.Length > 2048) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.metadata.error.tooLong"),
                    });
                }
            }
            {
                if (PerUserLimit < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.perUserLimit.error.invalid"),
                    });
                }
                if (PerUserLimit > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.perUserLimit.error.invalid"),
                    });
                }
            }
            {
                if (ScheduleEventId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.scheduleEventId.error.tooLong"),
                    });
                }
            }
            {
                if (MinimumShardCount < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.minimumShardCount.error.invalid"),
                    });
                }
                if (MinimumShardCount > 99) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.minimumShardCount.error.invalid"),
                    });
                }
            }
            {
                if (Rewards.Length > 100) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.rewards.error.tooMany"),
                    });
                }
            }
            {
                if (CreatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.createdAt.error.invalid"),
                    });
                }
                if (CreatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.createdAt.error.invalid"),
                    });
                }
            }
            {
                if (UpdatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.updatedAt.error.invalid"),
                    });
                }
                if (UpdatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.updatedAt.error.invalid"),
                    });
                }
            }
            {
                if (Revision < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.revision.error.invalid"),
                    });
                }
                if (Revision > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterModelMaster", "globalCounter.counterModelMaster.revision.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new CounterModelMaster {
                CounterModelId = CounterModelId,
                Name = Name,
                Description = Description,
                Metadata = Metadata,
                PerUserLimit = PerUserLimit,
                ScheduleEventId = ScheduleEventId,
                MinimumShardCount = MinimumShardCount,
                Rewards = Rewards?.Clone() as Gs2.Gs2GlobalCounter.Model.CounterReward[],
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt,
                Revision = Revision,
            };
        }
    }
}