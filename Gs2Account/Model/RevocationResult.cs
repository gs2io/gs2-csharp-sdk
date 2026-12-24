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
	public partial class RevocationResult : IComparable
	{
        public string RevocationResultId { set; get; }
        public string ScheduleKey { set; get; }
        public string UserId { set; get; }
        public int? Type { set; get; }
        public string Trigger { set; get; }
        public string Status { set; get; }
        public string Reason { set; get; }
        public int? Attempts { set; get; }
        public long? RequestedAt { set; get; }
        public long? CreatedAt { set; get; }
        public long? Revision { set; get; }
        public RevocationResult WithRevocationResultId(string revocationResultId) {
            this.RevocationResultId = revocationResultId;
            return this;
        }
        public RevocationResult WithScheduleKey(string scheduleKey) {
            this.ScheduleKey = scheduleKey;
            return this;
        }
        public RevocationResult WithUserId(string userId) {
            this.UserId = userId;
            return this;
        }
        public RevocationResult WithType(int? type) {
            this.Type = type;
            return this;
        }
        public RevocationResult WithTrigger(string trigger) {
            this.Trigger = trigger;
            return this;
        }
        public RevocationResult WithStatus(string status) {
            this.Status = status;
            return this;
        }
        public RevocationResult WithReason(string reason) {
            this.Reason = reason;
            return this;
        }
        public RevocationResult WithAttempts(int? attempts) {
            this.Attempts = attempts;
            return this;
        }
        public RevocationResult WithRequestedAt(long? requestedAt) {
            this.RequestedAt = requestedAt;
            return this;
        }
        public RevocationResult WithCreatedAt(long? createdAt) {
            this.CreatedAt = createdAt;
            return this;
        }
        public RevocationResult WithRevision(long? revision) {
            this.Revision = revision;
            return this;
        }

        private static System.Text.RegularExpressions.Regex _regionRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):account:(?<namespaceName>.+):revocationResult:(?<scheduleKey>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):account:(?<namespaceName>.+):revocationResult:(?<scheduleKey>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):account:(?<namespaceName>.+):revocationResult:(?<scheduleKey>.+)",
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

        private static System.Text.RegularExpressions.Regex _scheduleKeyRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):account:(?<namespaceName>.+):revocationResult:(?<scheduleKey>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetScheduleKeyFromGrn(
            string grn
        )
        {
            var match = _scheduleKeyRegex.Match(grn);
            if (!match.Success || !match.Groups["scheduleKey"].Success)
            {
                return null;
            }
            return match.Groups["scheduleKey"].Value;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static RevocationResult FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new RevocationResult()
                .WithRevocationResultId(!data.Keys.Contains("revocationResultId") || data["revocationResultId"] == null ? null : data["revocationResultId"].ToString())
                .WithScheduleKey(!data.Keys.Contains("scheduleKey") || data["scheduleKey"] == null ? null : data["scheduleKey"].ToString())
                .WithUserId(!data.Keys.Contains("userId") || data["userId"] == null ? null : data["userId"].ToString())
                .WithType(!data.Keys.Contains("type") || data["type"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["type"].ToString()))
                .WithTrigger(!data.Keys.Contains("trigger") || data["trigger"] == null ? null : data["trigger"].ToString())
                .WithStatus(!data.Keys.Contains("status") || data["status"] == null ? null : data["status"].ToString())
                .WithReason(!data.Keys.Contains("reason") || data["reason"] == null ? null : data["reason"].ToString())
                .WithAttempts(!data.Keys.Contains("attempts") || data["attempts"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["attempts"].ToString()))
                .WithRequestedAt(!data.Keys.Contains("requestedAt") || data["requestedAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["requestedAt"].ToString()))
                .WithCreatedAt(!data.Keys.Contains("createdAt") || data["createdAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["createdAt"].ToString()))
                .WithRevision(!data.Keys.Contains("revision") || data["revision"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["revision"].ToString()));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["revocationResultId"] = RevocationResultId,
                ["scheduleKey"] = ScheduleKey,
                ["userId"] = UserId,
                ["type"] = Type,
                ["trigger"] = Trigger,
                ["status"] = Status,
                ["reason"] = Reason,
                ["attempts"] = Attempts,
                ["requestedAt"] = RequestedAt,
                ["createdAt"] = CreatedAt,
                ["revision"] = Revision,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (RevocationResultId != null) {
                writer.WritePropertyName("revocationResultId");
                writer.Write(RevocationResultId.ToString());
            }
            if (ScheduleKey != null) {
                writer.WritePropertyName("scheduleKey");
                writer.Write(ScheduleKey.ToString());
            }
            if (UserId != null) {
                writer.WritePropertyName("userId");
                writer.Write(UserId.ToString());
            }
            if (Type != null) {
                writer.WritePropertyName("type");
                writer.Write((Type.ToString().Contains(".") ? (int)double.Parse(Type.ToString()) : int.Parse(Type.ToString())));
            }
            if (Trigger != null) {
                writer.WritePropertyName("trigger");
                writer.Write(Trigger.ToString());
            }
            if (Status != null) {
                writer.WritePropertyName("status");
                writer.Write(Status.ToString());
            }
            if (Reason != null) {
                writer.WritePropertyName("reason");
                writer.Write(Reason.ToString());
            }
            if (Attempts != null) {
                writer.WritePropertyName("attempts");
                writer.Write((Attempts.ToString().Contains(".") ? (int)double.Parse(Attempts.ToString()) : int.Parse(Attempts.ToString())));
            }
            if (RequestedAt != null) {
                writer.WritePropertyName("requestedAt");
                writer.Write((RequestedAt.ToString().Contains(".") ? (long)double.Parse(RequestedAt.ToString()) : long.Parse(RequestedAt.ToString())));
            }
            if (CreatedAt != null) {
                writer.WritePropertyName("createdAt");
                writer.Write((CreatedAt.ToString().Contains(".") ? (long)double.Parse(CreatedAt.ToString()) : long.Parse(CreatedAt.ToString())));
            }
            if (Revision != null) {
                writer.WritePropertyName("revision");
                writer.Write((Revision.ToString().Contains(".") ? (long)double.Parse(Revision.ToString()) : long.Parse(Revision.ToString())));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as RevocationResult;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type RevocationResult.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(RevocationResultId, other.RevocationResultId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ScheduleKey, other.ScheduleKey);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(UserId, other.UserId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Type, other.Type);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Trigger, other.Trigger);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Status, other.Status);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Reason, other.Reason);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Attempts, other.Attempts);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(RequestedAt, other.RequestedAt);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CreatedAt, other.CreatedAt);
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
                if (RevocationResultId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.revocationResultId.error.tooLong"),
                    });
                }
            }
            {
                if (ScheduleKey.Length > 256) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.scheduleKey.error.tooLong"),
                    });
                }
            }
            {
                if (UserId.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.userId.error.tooLong"),
                    });
                }
            }
            {
                if (Type < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.type.error.invalid"),
                    });
                }
                if (Type > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.type.error.invalid"),
                    });
                }
            }
            {
                switch (Trigger) {
                    case "deleteTakeOver":
                    case "deleteAccount":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("revocationResult", "account.revocationResult.trigger.error.invalid"),
                        });
                }
            }
            {
                switch (Status) {
                    case "revoked":
                    case "failed":
                    case "discarded":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("revocationResult", "account.revocationResult.status.error.invalid"),
                        });
                }
            }
            {
                if (Reason.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.reason.error.tooLong"),
                    });
                }
            }
            {
                if (Attempts < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.attempts.error.invalid"),
                    });
                }
                if (Attempts > 2147483646) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.attempts.error.invalid"),
                    });
                }
            }
            {
                if (RequestedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.requestedAt.error.invalid"),
                    });
                }
                if (RequestedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.requestedAt.error.invalid"),
                    });
                }
            }
            {
                if (CreatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.createdAt.error.invalid"),
                    });
                }
                if (CreatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.createdAt.error.invalid"),
                    });
                }
            }
            {
                if (Revision < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.revision.error.invalid"),
                    });
                }
                if (Revision > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("revocationResult", "account.revocationResult.revision.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new RevocationResult {
                RevocationResultId = RevocationResultId,
                ScheduleKey = ScheduleKey,
                UserId = UserId,
                Type = Type,
                Trigger = Trigger,
                Status = Status,
                Reason = Reason,
                Attempts = Attempts,
                RequestedAt = RequestedAt,
                CreatedAt = CreatedAt,
                Revision = Revision,
            };
        }
    }
}