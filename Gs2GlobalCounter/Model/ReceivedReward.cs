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
	public partial class ReceivedReward : IComparable
	{
        public string ReceivedRewardId { set; get; }
        public string CounterName { set; get; }
        public string UserId { set; get; }
        public string TargetId { set; get; }
        public long? Season { set; get; }
        public long[] ReceivedThresholds { set; get; }
        public long? CreatedAt { set; get; }
        public long? UpdatedAt { set; get; }
        public long? Revision { set; get; }
        public ReceivedReward WithReceivedRewardId(string receivedRewardId) {
            this.ReceivedRewardId = receivedRewardId;
            return this;
        }
        public ReceivedReward WithCounterName(string counterName) {
            this.CounterName = counterName;
            return this;
        }
        public ReceivedReward WithUserId(string userId) {
            this.UserId = userId;
            return this;
        }
        public ReceivedReward WithTargetId(string targetId) {
            this.TargetId = targetId;
            return this;
        }
        public ReceivedReward WithSeason(long? season) {
            this.Season = season;
            return this;
        }
        public ReceivedReward WithReceivedThresholds(long[] receivedThresholds) {
            this.ReceivedThresholds = receivedThresholds;
            return this;
        }
        public ReceivedReward WithCreatedAt(long? createdAt) {
            this.CreatedAt = createdAt;
            return this;
        }
        public ReceivedReward WithUpdatedAt(long? updatedAt) {
            this.UpdatedAt = updatedAt;
            return this;
        }
        public ReceivedReward WithRevision(long? revision) {
            this.Revision = revision;
            return this;
        }

        private static System.Text.RegularExpressions.Regex _regionRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):user:(?<userId>.+):reward:received:(?<counterName>.+):(?<targetId>.+):(?<season>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):user:(?<userId>.+):reward:received:(?<counterName>.+):(?<targetId>.+):(?<season>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):user:(?<userId>.+):reward:received:(?<counterName>.+):(?<targetId>.+):(?<season>.+)",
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

        private static System.Text.RegularExpressions.Regex _userIdRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):user:(?<userId>.+):reward:received:(?<counterName>.+):(?<targetId>.+):(?<season>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetUserIdFromGrn(
            string grn
        )
        {
            var match = _userIdRegex.Match(grn);
            if (!match.Success || !match.Groups["userId"].Success)
            {
                return null;
            }
            return match.Groups["userId"].Value;
        }

        private static System.Text.RegularExpressions.Regex _counterNameRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):user:(?<userId>.+):reward:received:(?<counterName>.+):(?<targetId>.+):(?<season>.+)",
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

        private static System.Text.RegularExpressions.Regex _targetIdRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):user:(?<userId>.+):reward:received:(?<counterName>.+):(?<targetId>.+):(?<season>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetTargetIdFromGrn(
            string grn
        )
        {
            var match = _targetIdRegex.Match(grn);
            if (!match.Success || !match.Groups["targetId"].Success)
            {
                return null;
            }
            return match.Groups["targetId"].Value;
        }

        private static System.Text.RegularExpressions.Regex _seasonRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):globalCounter:(?<namespaceName>.+):user:(?<userId>.+):reward:received:(?<counterName>.+):(?<targetId>.+):(?<season>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetSeasonFromGrn(
            string grn
        )
        {
            var match = _seasonRegex.Match(grn);
            if (!match.Success || !match.Groups["season"].Success)
            {
                return null;
            }
            return match.Groups["season"].Value;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static ReceivedReward FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new ReceivedReward()
                .WithReceivedRewardId(!data.Keys.Contains("receivedRewardId") || data["receivedRewardId"] == null ? null : data["receivedRewardId"].ToString())
                .WithCounterName(!data.Keys.Contains("counterName") || data["counterName"] == null ? null : data["counterName"].ToString())
                .WithUserId(!data.Keys.Contains("userId") || data["userId"] == null ? null : data["userId"].ToString())
                .WithTargetId(!data.Keys.Contains("targetId") || data["targetId"] == null ? null : data["targetId"].ToString())
                .WithSeason(!data.Keys.Contains("season") || data["season"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["season"].ToString()))
                .WithReceivedThresholds(!data.Keys.Contains("receivedThresholds") || data["receivedThresholds"] == null || !data["receivedThresholds"].IsArray ? null : data["receivedThresholds"].Cast<JsonData>().Select(v => {
                    return (v.ToString().Contains(".") ? (long)double.Parse(v.ToString()) : long.Parse(v.ToString()));
                }).ToArray())
                .WithCreatedAt(!data.Keys.Contains("createdAt") || data["createdAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["createdAt"].ToString()))
                .WithUpdatedAt(!data.Keys.Contains("updatedAt") || data["updatedAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["updatedAt"].ToString()))
                .WithRevision(!data.Keys.Contains("revision") || data["revision"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["revision"].ToString()));
        }

        public JsonData ToJson()
        {
            JsonData receivedThresholdsJsonData = null;
            if (ReceivedThresholds != null && ReceivedThresholds.Length > 0)
            {
                receivedThresholdsJsonData = new JsonData();
                foreach (var receivedThreshold in ReceivedThresholds)
                {
                    receivedThresholdsJsonData.Add(receivedThreshold);
                }
            }
            return new JsonData {
                ["receivedRewardId"] = ReceivedRewardId,
                ["counterName"] = CounterName,
                ["userId"] = UserId,
                ["targetId"] = TargetId,
                ["season"] = Season,
                ["receivedThresholds"] = receivedThresholdsJsonData,
                ["createdAt"] = CreatedAt,
                ["updatedAt"] = UpdatedAt,
                ["revision"] = Revision,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (ReceivedRewardId != null) {
                writer.WritePropertyName("receivedRewardId");
                writer.Write(ReceivedRewardId.ToString());
            }
            if (CounterName != null) {
                writer.WritePropertyName("counterName");
                writer.Write(CounterName.ToString());
            }
            if (UserId != null) {
                writer.WritePropertyName("userId");
                writer.Write(UserId.ToString());
            }
            if (TargetId != null) {
                writer.WritePropertyName("targetId");
                writer.Write(TargetId.ToString());
            }
            if (Season != null) {
                writer.WritePropertyName("season");
                writer.Write((Season.ToString().Contains(".") ? (long)double.Parse(Season.ToString()) : long.Parse(Season.ToString())));
            }
            if (ReceivedThresholds != null) {
                writer.WritePropertyName("receivedThresholds");
                writer.WriteArrayStart();
                foreach (var receivedThreshold in ReceivedThresholds)
                {
                    writer.Write((receivedThreshold.ToString().Contains(".") ? (long)double.Parse(receivedThreshold.ToString()) : long.Parse(receivedThreshold.ToString())));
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
            var other = obj as ReceivedReward;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type ReceivedReward.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(ReceivedRewardId, other.ReceivedRewardId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CounterName, other.CounterName);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(UserId, other.UserId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(TargetId, other.TargetId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Season, other.Season);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.CompareArray(ReceivedThresholds, other.ReceivedThresholds);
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
                if (ReceivedRewardId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.receivedRewardId.error.tooLong"),
                    });
                }
            }
            {
                if (CounterName.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.counterName.error.tooLong"),
                    });
                }
            }
            {
                if (UserId.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.userId.error.tooLong"),
                    });
                }
            }
            {
                if (TargetId.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.targetId.error.tooLong"),
                    });
                }
            }
            {
                if (Season < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.season.error.invalid"),
                    });
                }
                if (Season > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.season.error.invalid"),
                    });
                }
            }
            {
                if (ReceivedThresholds.Length > 100) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.receivedThresholds.error.tooMany"),
                    });
                }
            }
            {
                if (CreatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.createdAt.error.invalid"),
                    });
                }
                if (CreatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.createdAt.error.invalid"),
                    });
                }
            }
            {
                if (UpdatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.updatedAt.error.invalid"),
                    });
                }
                if (UpdatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.updatedAt.error.invalid"),
                    });
                }
            }
            {
                if (Revision < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.revision.error.invalid"),
                    });
                }
                if (Revision > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedReward", "globalCounter.receivedReward.revision.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new ReceivedReward {
                ReceivedRewardId = ReceivedRewardId,
                CounterName = CounterName,
                UserId = UserId,
                TargetId = TargetId,
                Season = Season,
                ReceivedThresholds = ReceivedThresholds?.Clone() as long[],
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt,
                Revision = Revision,
            };
        }
    }
}