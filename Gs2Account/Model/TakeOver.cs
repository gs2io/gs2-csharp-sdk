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
	public partial class TakeOver : IComparable
	{
        public string TakeOverId { set; get; }
        public string UserId { set; get; }
        public int? Type { set; get; }
        public string UserIdentifier { set; get; }
        public string Password { set; get; }
        public bool? Revocable { set; get; }
        public long? CreatedAt { set; get; }
        public long? ExpiresAt { set; get; }
        public int? FailedAttempts { set; get; }
        public long? Revision { set; get; }
        public TakeOver WithTakeOverId(string takeOverId) {
            this.TakeOverId = takeOverId;
            return this;
        }
        public TakeOver WithUserId(string userId) {
            this.UserId = userId;
            return this;
        }
        public TakeOver WithType(int? type) {
            this.Type = type;
            return this;
        }
        public TakeOver WithUserIdentifier(string userIdentifier) {
            this.UserIdentifier = userIdentifier;
            return this;
        }
        public TakeOver WithPassword(string password) {
            this.Password = password;
            return this;
        }
        public TakeOver WithRevocable(bool? revocable) {
            this.Revocable = revocable;
            return this;
        }
        public TakeOver WithCreatedAt(long? createdAt) {
            this.CreatedAt = createdAt;
            return this;
        }
        public TakeOver WithExpiresAt(long? expiresAt) {
            this.ExpiresAt = expiresAt;
            return this;
        }
        public TakeOver WithFailedAttempts(int? failedAttempts) {
            this.FailedAttempts = failedAttempts;
            return this;
        }
        public TakeOver WithRevision(long? revision) {
            this.Revision = revision;
            return this;
        }

        private static System.Text.RegularExpressions.Regex _regionRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):account:(?<namespaceName>.+):takeOver:(?<type>.+):(?<userIdentifier>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):account:(?<namespaceName>.+):takeOver:(?<type>.+):(?<userIdentifier>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):account:(?<namespaceName>.+):takeOver:(?<type>.+):(?<userIdentifier>.+)",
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

        private static System.Text.RegularExpressions.Regex _typeRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):account:(?<namespaceName>.+):takeOver:(?<type>.+):(?<userIdentifier>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetTypeFromGrn(
            string grn
        )
        {
            var match = _typeRegex.Match(grn);
            if (!match.Success || !match.Groups["type"].Success)
            {
                return null;
            }
            return match.Groups["type"].Value;
        }

        private static System.Text.RegularExpressions.Regex _userIdentifierRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):account:(?<namespaceName>.+):takeOver:(?<type>.+):(?<userIdentifier>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetUserIdentifierFromGrn(
            string grn
        )
        {
            var match = _userIdentifierRegex.Match(grn);
            if (!match.Success || !match.Groups["userIdentifier"].Success)
            {
                return null;
            }
            return match.Groups["userIdentifier"].Value;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static TakeOver FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new TakeOver()
                .WithTakeOverId(!data.Keys.Contains("takeOverId") || data["takeOverId"] == null ? null : data["takeOverId"].ToString())
                .WithUserId(!data.Keys.Contains("userId") || data["userId"] == null ? null : data["userId"].ToString())
                .WithType(!data.Keys.Contains("type") || data["type"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["type"].ToString()))
                .WithUserIdentifier(!data.Keys.Contains("userIdentifier") || data["userIdentifier"] == null ? null : data["userIdentifier"].ToString())
                .WithPassword(!data.Keys.Contains("password") || data["password"] == null ? null : data["password"].ToString())
                .WithRevocable(!data.Keys.Contains("revocable") || data["revocable"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableBool(data["revocable"].ToString()))
                .WithCreatedAt(!data.Keys.Contains("createdAt") || data["createdAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["createdAt"].ToString()))
                .WithExpiresAt(!data.Keys.Contains("expiresAt") || data["expiresAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["expiresAt"].ToString()))
                .WithFailedAttempts(!data.Keys.Contains("failedAttempts") || data["failedAttempts"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["failedAttempts"].ToString()))
                .WithRevision(!data.Keys.Contains("revision") || data["revision"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["revision"].ToString()));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["takeOverId"] = TakeOverId,
                ["userId"] = UserId,
                ["type"] = Type,
                ["userIdentifier"] = UserIdentifier,
                ["password"] = Password,
                ["revocable"] = Revocable,
                ["createdAt"] = CreatedAt,
                ["expiresAt"] = ExpiresAt,
                ["failedAttempts"] = FailedAttempts,
                ["revision"] = Revision,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (TakeOverId != null) {
                writer.WritePropertyName("takeOverId");
                writer.Write(TakeOverId.ToString());
            }
            if (UserId != null) {
                writer.WritePropertyName("userId");
                writer.Write(UserId.ToString());
            }
            if (Type != null) {
                writer.WritePropertyName("type");
                writer.Write((Type.ToString().Contains(".") ? (int)double.Parse(Type.ToString()) : int.Parse(Type.ToString())));
            }
            if (UserIdentifier != null) {
                writer.WritePropertyName("userIdentifier");
                writer.Write(UserIdentifier.ToString());
            }
            if (Password != null) {
                writer.WritePropertyName("password");
                writer.Write(Password.ToString());
            }
            if (Revocable != null) {
                writer.WritePropertyName("revocable");
                writer.Write(bool.Parse(Revocable.ToString()));
            }
            if (CreatedAt != null) {
                writer.WritePropertyName("createdAt");
                writer.Write((CreatedAt.ToString().Contains(".") ? (long)double.Parse(CreatedAt.ToString()) : long.Parse(CreatedAt.ToString())));
            }
            if (ExpiresAt != null) {
                writer.WritePropertyName("expiresAt");
                writer.Write((ExpiresAt.ToString().Contains(".") ? (long)double.Parse(ExpiresAt.ToString()) : long.Parse(ExpiresAt.ToString())));
            }
            if (FailedAttempts != null) {
                writer.WritePropertyName("failedAttempts");
                writer.Write((FailedAttempts.ToString().Contains(".") ? (int)double.Parse(FailedAttempts.ToString()) : int.Parse(FailedAttempts.ToString())));
            }
            if (Revision != null) {
                writer.WritePropertyName("revision");
                writer.Write((Revision.ToString().Contains(".") ? (long)double.Parse(Revision.ToString()) : long.Parse(Revision.ToString())));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as TakeOver;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type TakeOver.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(TakeOverId, other.TakeOverId);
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
            diff = ModelComparer.Compare(UserIdentifier, other.UserIdentifier);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Password, other.Password);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Revocable, other.Revocable);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CreatedAt, other.CreatedAt);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ExpiresAt, other.ExpiresAt);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(FailedAttempts, other.FailedAttempts);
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
                if (TakeOverId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.takeOverId.error.tooLong"),
                    });
                }
            }
            {
                if (UserId.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.userId.error.tooLong"),
                    });
                }
            }
            {
                if (Type < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.type.error.invalid"),
                    });
                }
                if (Type > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.type.error.invalid"),
                    });
                }
            }
            {
                if (UserIdentifier.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.userIdentifier.error.tooLong"),
                    });
                }
            }
            {
                if (Password.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.password.error.tooLong"),
                    });
                }
            }
            {
            }
            {
                if (CreatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.createdAt.error.invalid"),
                    });
                }
                if (CreatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.createdAt.error.invalid"),
                    });
                }
            }
            {
                if (ExpiresAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.expiresAt.error.invalid"),
                    });
                }
                if (ExpiresAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.expiresAt.error.invalid"),
                    });
                }
            }
            {
                if (FailedAttempts < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.failedAttempts.error.invalid"),
                    });
                }
                if (FailedAttempts > 2147483645) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.failedAttempts.error.invalid"),
                    });
                }
            }
            {
                if (Revision < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.revision.error.invalid"),
                    });
                }
                if (Revision > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("takeOver", "account.takeOver.revision.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new TakeOver {
                TakeOverId = TakeOverId,
                UserId = UserId,
                Type = Type,
                UserIdentifier = UserIdentifier,
                Password = Password,
                Revocable = Revocable,
                CreatedAt = CreatedAt,
                ExpiresAt = ExpiresAt,
                FailedAttempts = FailedAttempts,
                Revision = Revision,
            };
        }
    }
}