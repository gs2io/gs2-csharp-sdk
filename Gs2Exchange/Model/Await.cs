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

namespace Gs2.Gs2Exchange.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class Await : IComparable
	{
        public string AwaitId { set; get; }
        public string UserId { set; get; }
        public string RateName { set; get; }
        public string Name { set; get; }
        public int? Count { set; get; }
        public int? SkipSeconds { set; get; }
        public Gs2.Gs2Exchange.Model.Config[] Config { set; get; }
        public Gs2.Core.Model.AcquireAction[] RevertAcquireActions { set; get; }
        public long? AcquirableAt { set; get; }
        public long? ExchangedAt { set; get; }
        public long? CreatedAt { set; get; }
        public long? Revision { set; get; }
        public Await WithAwaitId(string awaitId) {
            this.AwaitId = awaitId;
            return this;
        }
        public Await WithUserId(string userId) {
            this.UserId = userId;
            return this;
        }
        public Await WithRateName(string rateName) {
            this.RateName = rateName;
            return this;
        }
        public Await WithName(string name) {
            this.Name = name;
            return this;
        }
        public Await WithCount(int? count) {
            this.Count = count;
            return this;
        }
        public Await WithSkipSeconds(int? skipSeconds) {
            this.SkipSeconds = skipSeconds;
            return this;
        }
        public Await WithConfig(Gs2.Gs2Exchange.Model.Config[] config) {
            this.Config = config;
            return this;
        }
        public Await WithRevertAcquireActions(Gs2.Core.Model.AcquireAction[] revertAcquireActions) {
            this.RevertAcquireActions = revertAcquireActions;
            return this;
        }
        public Await WithAcquirableAt(long? acquirableAt) {
            this.AcquirableAt = acquirableAt;
            return this;
        }
        public Await WithExchangedAt(long? exchangedAt) {
            this.ExchangedAt = exchangedAt;
            return this;
        }
        public Await WithCreatedAt(long? createdAt) {
            this.CreatedAt = createdAt;
            return this;
        }
        public Await WithRevision(long? revision) {
            this.Revision = revision;
            return this;
        }

        private static System.Text.RegularExpressions.Regex _regionRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):exchange:(?<namespaceName>.+):user:(?<userId>.+):await:(?<awaitName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):exchange:(?<namespaceName>.+):user:(?<userId>.+):await:(?<awaitName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):exchange:(?<namespaceName>.+):user:(?<userId>.+):await:(?<awaitName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):exchange:(?<namespaceName>.+):user:(?<userId>.+):await:(?<awaitName>.+)",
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

        private static System.Text.RegularExpressions.Regex _awaitNameRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):exchange:(?<namespaceName>.+):user:(?<userId>.+):await:(?<awaitName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetAwaitNameFromGrn(
            string grn
        )
        {
            var match = _awaitNameRegex.Match(grn);
            if (!match.Success || !match.Groups["awaitName"].Success)
            {
                return null;
            }
            return match.Groups["awaitName"].Value;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static Await FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new Await()
                .WithAwaitId(!data.Keys.Contains("awaitId") || data["awaitId"] == null ? null : data["awaitId"].ToString())
                .WithUserId(!data.Keys.Contains("userId") || data["userId"] == null ? null : data["userId"].ToString())
                .WithRateName(!data.Keys.Contains("rateName") || data["rateName"] == null ? null : data["rateName"].ToString())
                .WithName(!data.Keys.Contains("name") || data["name"] == null ? null : data["name"].ToString())
                .WithCount(!data.Keys.Contains("count") || data["count"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["count"].ToString()))
                .WithSkipSeconds(!data.Keys.Contains("skipSeconds") || data["skipSeconds"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["skipSeconds"].ToString()))
                .WithConfig(!data.Keys.Contains("config") || data["config"] == null || !data["config"].IsArray ? null : data["config"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2Exchange.Model.Config.FromJson(v);
                }).ToArray())
                .WithRevertAcquireActions(!data.Keys.Contains("revertAcquireActions") || data["revertAcquireActions"] == null || !data["revertAcquireActions"].IsArray ? null : data["revertAcquireActions"].Cast<JsonData>().Select(v => {
                    return Gs2.Core.Model.AcquireAction.FromJson(v);
                }).ToArray())
                .WithAcquirableAt(!data.Keys.Contains("acquirableAt") || data["acquirableAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["acquirableAt"].ToString()))
                .WithExchangedAt(!data.Keys.Contains("exchangedAt") || data["exchangedAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["exchangedAt"].ToString()))
                .WithCreatedAt(!data.Keys.Contains("createdAt") || data["createdAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["createdAt"].ToString()))
                .WithRevision(!data.Keys.Contains("revision") || data["revision"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["revision"].ToString()));
        }

        public JsonData ToJson()
        {
            JsonData configJsonData = null;
            if (Config != null && Config.Length > 0)
            {
                configJsonData = new JsonData();
                foreach (var confi in Config)
                {
                    configJsonData.Add(confi.ToJson());
                }
            }
            JsonData revertAcquireActionsJsonData = null;
            if (RevertAcquireActions != null && RevertAcquireActions.Length > 0)
            {
                revertAcquireActionsJsonData = new JsonData();
                foreach (var revertAcquireAction in RevertAcquireActions)
                {
                    revertAcquireActionsJsonData.Add(revertAcquireAction.ToJson());
                }
            }
            return new JsonData {
                ["awaitId"] = AwaitId,
                ["userId"] = UserId,
                ["rateName"] = RateName,
                ["name"] = Name,
                ["count"] = Count,
                ["skipSeconds"] = SkipSeconds,
                ["config"] = configJsonData,
                ["revertAcquireActions"] = revertAcquireActionsJsonData,
                ["acquirableAt"] = AcquirableAt,
                ["exchangedAt"] = ExchangedAt,
                ["createdAt"] = CreatedAt,
                ["revision"] = Revision,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (AwaitId != null) {
                writer.WritePropertyName("awaitId");
                writer.Write(AwaitId.ToString());
            }
            if (UserId != null) {
                writer.WritePropertyName("userId");
                writer.Write(UserId.ToString());
            }
            if (RateName != null) {
                writer.WritePropertyName("rateName");
                writer.Write(RateName.ToString());
            }
            if (Name != null) {
                writer.WritePropertyName("name");
                writer.Write(Name.ToString());
            }
            if (Count != null) {
                writer.WritePropertyName("count");
                writer.Write((Count.ToString().Contains(".") ? (int)double.Parse(Count.ToString()) : int.Parse(Count.ToString())));
            }
            if (SkipSeconds != null) {
                writer.WritePropertyName("skipSeconds");
                writer.Write((SkipSeconds.ToString().Contains(".") ? (int)double.Parse(SkipSeconds.ToString()) : int.Parse(SkipSeconds.ToString())));
            }
            if (Config != null) {
                writer.WritePropertyName("config");
                writer.WriteArrayStart();
                foreach (var confi in Config)
                {
                    if (confi != null) {
                        confi.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            if (RevertAcquireActions != null) {
                writer.WritePropertyName("revertAcquireActions");
                writer.WriteArrayStart();
                foreach (var revertAcquireAction in RevertAcquireActions)
                {
                    if (revertAcquireAction != null) {
                        revertAcquireAction.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            if (AcquirableAt != null) {
                writer.WritePropertyName("acquirableAt");
                writer.Write((AcquirableAt.ToString().Contains(".") ? (long)double.Parse(AcquirableAt.ToString()) : long.Parse(AcquirableAt.ToString())));
            }
            if (ExchangedAt != null) {
                writer.WritePropertyName("exchangedAt");
                writer.Write((ExchangedAt.ToString().Contains(".") ? (long)double.Parse(ExchangedAt.ToString()) : long.Parse(ExchangedAt.ToString())));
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
            var other = obj as Await;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type Await.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(AwaitId, other.AwaitId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(UserId, other.UserId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(RateName, other.RateName);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Name, other.Name);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Count, other.Count);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(SkipSeconds, other.SkipSeconds);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.CompareArray(Config, other.Config);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.CompareArray(RevertAcquireActions, other.RevertAcquireActions);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(AcquirableAt, other.AcquirableAt);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ExchangedAt, other.ExchangedAt);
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
                if (AwaitId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.awaitId.error.tooLong"),
                    });
                }
            }
            {
                if (UserId.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.userId.error.tooLong"),
                    });
                }
            }
            {
                if (RateName.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.rateName.error.tooLong"),
                    });
                }
            }
            {
                if (Name.Length > 36) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.name.error.tooLong"),
                    });
                }
            }
            {
                if (Count < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.count.error.invalid"),
                    });
                }
                if (Count > 10000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.count.error.invalid"),
                    });
                }
            }
            {
                if (SkipSeconds < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.skipSeconds.error.invalid"),
                    });
                }
                if (SkipSeconds > 2147483646) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.skipSeconds.error.invalid"),
                    });
                }
            }
            {
                if (Config.Length > 32) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.config.error.tooMany"),
                    });
                }
            }
            {
                if (RevertAcquireActions.Length > 100) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.revertAcquireActions.error.tooMany"),
                    });
                }
            }
            {
                if (AcquirableAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.acquirableAt.error.invalid"),
                    });
                }
                if (AcquirableAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.acquirableAt.error.invalid"),
                    });
                }
            }
            {
                if (ExchangedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.exchangedAt.error.invalid"),
                    });
                }
                if (ExchangedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.exchangedAt.error.invalid"),
                    });
                }
            }
            {
                if (CreatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.createdAt.error.invalid"),
                    });
                }
                if (CreatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.createdAt.error.invalid"),
                    });
                }
            }
            {
                if (Revision < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.revision.error.invalid"),
                    });
                }
                if (Revision > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("await", "exchange.await.revision.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new Await {
                AwaitId = AwaitId,
                UserId = UserId,
                RateName = RateName,
                Name = Name,
                Count = Count,
                SkipSeconds = SkipSeconds,
                Config = Config?.Clone() as Gs2.Gs2Exchange.Model.Config[],
                RevertAcquireActions = RevertAcquireActions?.Clone() as Gs2.Core.Model.AcquireAction[],
                AcquirableAt = AcquirableAt,
                ExchangedAt = ExchangedAt,
                CreatedAt = CreatedAt,
                Revision = Revision,
            };
        }
    }
}