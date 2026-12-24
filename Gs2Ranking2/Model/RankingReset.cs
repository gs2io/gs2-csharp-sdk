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

namespace Gs2.Gs2Ranking2.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class RankingReset : IComparable
	{
        public string RankingType { set; get; }
        public string RankingName { set; get; }
        public long? Season { set; get; }
        public long? ResetAt { set; get; }
        public RankingReset WithRankingType(string rankingType) {
            this.RankingType = rankingType;
            return this;
        }
        public RankingReset WithRankingName(string rankingName) {
            this.RankingName = rankingName;
            return this;
        }
        public RankingReset WithSeason(long? season) {
            this.Season = season;
            return this;
        }
        public RankingReset WithResetAt(long? resetAt) {
            this.ResetAt = resetAt;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static RankingReset FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new RankingReset()
                .WithRankingType(!data.Keys.Contains("rankingType") || data["rankingType"] == null ? null : data["rankingType"].ToString())
                .WithRankingName(!data.Keys.Contains("rankingName") || data["rankingName"] == null ? null : data["rankingName"].ToString())
                .WithSeason(!data.Keys.Contains("season") || data["season"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["season"].ToString()))
                .WithResetAt(!data.Keys.Contains("resetAt") || data["resetAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["resetAt"].ToString()));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["rankingType"] = RankingType,
                ["rankingName"] = RankingName,
                ["season"] = Season,
                ["resetAt"] = ResetAt,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (RankingType != null) {
                writer.WritePropertyName("rankingType");
                writer.Write(RankingType.ToString());
            }
            if (RankingName != null) {
                writer.WritePropertyName("rankingName");
                writer.Write(RankingName.ToString());
            }
            if (Season != null) {
                writer.WritePropertyName("season");
                writer.Write((Season.ToString().Contains(".") ? (long)double.Parse(Season.ToString()) : long.Parse(Season.ToString())));
            }
            if (ResetAt != null) {
                writer.WritePropertyName("resetAt");
                writer.Write((ResetAt.ToString().Contains(".") ? (long)double.Parse(ResetAt.ToString()) : long.Parse(ResetAt.ToString())));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as RankingReset;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type RankingReset.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(RankingType, other.RankingType);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(RankingName, other.RankingName);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Season, other.Season);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ResetAt, other.ResetAt);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                switch (RankingType) {
                    case "global":
                    case "cluster":
                    case "subscribe":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("rankingReset", "ranking2.rankingReset.rankingType.error.invalid"),
                        });
                }
            }
            {
                if (RankingName.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("rankingReset", "ranking2.rankingReset.rankingName.error.tooLong"),
                    });
                }
            }
            {
                if (Season < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("rankingReset", "ranking2.rankingReset.season.error.invalid"),
                    });
                }
                if (Season > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("rankingReset", "ranking2.rankingReset.season.error.invalid"),
                    });
                }
            }
            {
                if (ResetAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("rankingReset", "ranking2.rankingReset.resetAt.error.invalid"),
                    });
                }
                if (ResetAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("rankingReset", "ranking2.rankingReset.resetAt.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new RankingReset {
                RankingType = RankingType,
                RankingName = RankingName,
                Season = Season,
                ResetAt = ResetAt,
            };
        }
    }
}