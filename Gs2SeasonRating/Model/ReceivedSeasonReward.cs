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

namespace Gs2.Gs2SeasonRating.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class ReceivedSeasonReward : IComparable
	{
        public string ReceivedSeasonRewardId { set; get; }
        public string SeasonName { set; get; }
        public string UserId { set; get; }
        public long? ReceivedAt { set; get; }
        public long? Revision { set; get; }
        public ReceivedSeasonReward WithReceivedSeasonRewardId(string receivedSeasonRewardId) {
            this.ReceivedSeasonRewardId = receivedSeasonRewardId;
            return this;
        }
        public ReceivedSeasonReward WithSeasonName(string seasonName) {
            this.SeasonName = seasonName;
            return this;
        }
        public ReceivedSeasonReward WithUserId(string userId) {
            this.UserId = userId;
            return this;
        }
        public ReceivedSeasonReward WithReceivedAt(long? receivedAt) {
            this.ReceivedAt = receivedAt;
            return this;
        }
        public ReceivedSeasonReward WithRevision(long? revision) {
            this.Revision = revision;
            return this;
        }

        private static System.Text.RegularExpressions.Regex _regionRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):seasonRating:(?<namespaceName>.+):user:(?<userId>.+):reward:received:(?<seasonName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):seasonRating:(?<namespaceName>.+):user:(?<userId>.+):reward:received:(?<seasonName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):seasonRating:(?<namespaceName>.+):user:(?<userId>.+):reward:received:(?<seasonName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):seasonRating:(?<namespaceName>.+):user:(?<userId>.+):reward:received:(?<seasonName>.+)",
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

        private static System.Text.RegularExpressions.Regex _seasonNameRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):seasonRating:(?<namespaceName>.+):user:(?<userId>.+):reward:received:(?<seasonName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetSeasonNameFromGrn(
            string grn
        )
        {
            var match = _seasonNameRegex.Match(grn);
            if (!match.Success || !match.Groups["seasonName"].Success)
            {
                return null;
            }
            return match.Groups["seasonName"].Value;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static ReceivedSeasonReward FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new ReceivedSeasonReward()
                .WithReceivedSeasonRewardId(!data.Keys.Contains("receivedSeasonRewardId") || data["receivedSeasonRewardId"] == null ? null : data["receivedSeasonRewardId"].ToString())
                .WithSeasonName(!data.Keys.Contains("seasonName") || data["seasonName"] == null ? null : data["seasonName"].ToString())
                .WithUserId(!data.Keys.Contains("userId") || data["userId"] == null ? null : data["userId"].ToString())
                .WithReceivedAt(!data.Keys.Contains("receivedAt") || data["receivedAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["receivedAt"].ToString()))
                .WithRevision(!data.Keys.Contains("revision") || data["revision"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["revision"].ToString()));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["receivedSeasonRewardId"] = ReceivedSeasonRewardId,
                ["seasonName"] = SeasonName,
                ["userId"] = UserId,
                ["receivedAt"] = ReceivedAt,
                ["revision"] = Revision,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (ReceivedSeasonRewardId != null) {
                writer.WritePropertyName("receivedSeasonRewardId");
                writer.Write(ReceivedSeasonRewardId.ToString());
            }
            if (SeasonName != null) {
                writer.WritePropertyName("seasonName");
                writer.Write(SeasonName.ToString());
            }
            if (UserId != null) {
                writer.WritePropertyName("userId");
                writer.Write(UserId.ToString());
            }
            if (ReceivedAt != null) {
                writer.WritePropertyName("receivedAt");
                writer.Write((ReceivedAt.ToString().Contains(".") ? (long)double.Parse(ReceivedAt.ToString()) : long.Parse(ReceivedAt.ToString())));
            }
            if (Revision != null) {
                writer.WritePropertyName("revision");
                writer.Write((Revision.ToString().Contains(".") ? (long)double.Parse(Revision.ToString()) : long.Parse(Revision.ToString())));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as ReceivedSeasonReward;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type ReceivedSeasonReward.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(ReceivedSeasonRewardId, other.ReceivedSeasonRewardId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(SeasonName, other.SeasonName);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(UserId, other.UserId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ReceivedAt, other.ReceivedAt);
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
                if (ReceivedSeasonRewardId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedSeasonReward", "seasonRating.receivedSeasonReward.receivedSeasonRewardId.error.tooLong"),
                    });
                }
            }
            {
                if (SeasonName.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedSeasonReward", "seasonRating.receivedSeasonReward.seasonName.error.tooLong"),
                    });
                }
            }
            {
                if (UserId.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedSeasonReward", "seasonRating.receivedSeasonReward.userId.error.tooLong"),
                    });
                }
            }
            {
                if (ReceivedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedSeasonReward", "seasonRating.receivedSeasonReward.receivedAt.error.invalid"),
                    });
                }
                if (ReceivedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedSeasonReward", "seasonRating.receivedSeasonReward.receivedAt.error.invalid"),
                    });
                }
            }
            {
                if (Revision < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedSeasonReward", "seasonRating.receivedSeasonReward.revision.error.invalid"),
                    });
                }
                if (Revision > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("receivedSeasonReward", "seasonRating.receivedSeasonReward.revision.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new ReceivedSeasonReward {
                ReceivedSeasonRewardId = ReceivedSeasonRewardId,
                SeasonName = SeasonName,
                UserId = UserId,
                ReceivedAt = ReceivedAt,
                Revision = Revision,
            };
        }
    }
}