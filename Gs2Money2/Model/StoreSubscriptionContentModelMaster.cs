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

namespace Gs2.Gs2Money2.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class StoreSubscriptionContentModelMaster : IComparable
	{
        public string StoreSubscriptionContentModelId { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public string Metadata { set; get; }
        public string ScheduleNamespaceId { set; get; }
        public string TriggerName { set; get; }
        public string TriggerStartMode { set; get; }
        public int? ReallocateSpanDays { set; get; }
        public string TriggerExtendMode { set; get; }
        public int? RollupHour { set; get; }
        public Gs2.Gs2Money2.Model.AppleAppStoreSubscriptionContent AppleAppStore { set; get; }
        public Gs2.Gs2Money2.Model.GooglePlaySubscriptionContent GooglePlay { set; get; }
        public long? CreatedAt { set; get; }
        public long? UpdatedAt { set; get; }
        public long? Revision { set; get; }
        public StoreSubscriptionContentModelMaster WithStoreSubscriptionContentModelId(string storeSubscriptionContentModelId) {
            this.StoreSubscriptionContentModelId = storeSubscriptionContentModelId;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithName(string name) {
            this.Name = name;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithDescription(string description) {
            this.Description = description;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithMetadata(string metadata) {
            this.Metadata = metadata;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithScheduleNamespaceId(string scheduleNamespaceId) {
            this.ScheduleNamespaceId = scheduleNamespaceId;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithTriggerName(string triggerName) {
            this.TriggerName = triggerName;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithTriggerStartMode(string triggerStartMode) {
            this.TriggerStartMode = triggerStartMode;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithReallocateSpanDays(int? reallocateSpanDays) {
            this.ReallocateSpanDays = reallocateSpanDays;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithTriggerExtendMode(string triggerExtendMode) {
            this.TriggerExtendMode = triggerExtendMode;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithRollupHour(int? rollupHour) {
            this.RollupHour = rollupHour;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithAppleAppStore(Gs2.Gs2Money2.Model.AppleAppStoreSubscriptionContent appleAppStore) {
            this.AppleAppStore = appleAppStore;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithGooglePlay(Gs2.Gs2Money2.Model.GooglePlaySubscriptionContent googlePlay) {
            this.GooglePlay = googlePlay;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithCreatedAt(long? createdAt) {
            this.CreatedAt = createdAt;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithUpdatedAt(long? updatedAt) {
            this.UpdatedAt = updatedAt;
            return this;
        }
        public StoreSubscriptionContentModelMaster WithRevision(long? revision) {
            this.Revision = revision;
            return this;
        }

        private static System.Text.RegularExpressions.Regex _regionRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):money2:(?<namespaceName>.+):master:subscription:content:(?<contentName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):money2:(?<namespaceName>.+):master:subscription:content:(?<contentName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):money2:(?<namespaceName>.+):master:subscription:content:(?<contentName>.+)",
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

        private static System.Text.RegularExpressions.Regex _contentNameRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):money2:(?<namespaceName>.+):master:subscription:content:(?<contentName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetContentNameFromGrn(
            string grn
        )
        {
            var match = _contentNameRegex.Match(grn);
            if (!match.Success || !match.Groups["contentName"].Success)
            {
                return null;
            }
            return match.Groups["contentName"].Value;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static StoreSubscriptionContentModelMaster FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new StoreSubscriptionContentModelMaster()
                .WithStoreSubscriptionContentModelId(!data.Keys.Contains("storeSubscriptionContentModelId") || data["storeSubscriptionContentModelId"] == null ? null : data["storeSubscriptionContentModelId"].ToString())
                .WithName(!data.Keys.Contains("name") || data["name"] == null ? null : data["name"].ToString())
                .WithDescription(!data.Keys.Contains("description") || data["description"] == null ? null : data["description"].ToString())
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : data["metadata"].ToString())
                .WithScheduleNamespaceId(!data.Keys.Contains("scheduleNamespaceId") || data["scheduleNamespaceId"] == null ? null : data["scheduleNamespaceId"].ToString())
                .WithTriggerName(!data.Keys.Contains("triggerName") || data["triggerName"] == null ? null : data["triggerName"].ToString())
                .WithTriggerStartMode(!data.Keys.Contains("triggerStartMode") || data["triggerStartMode"] == null ? null : data["triggerStartMode"].ToString())
                .WithReallocateSpanDays(!data.Keys.Contains("reallocateSpanDays") || data["reallocateSpanDays"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["reallocateSpanDays"].ToString()))
                .WithTriggerExtendMode(!data.Keys.Contains("triggerExtendMode") || data["triggerExtendMode"] == null ? null : data["triggerExtendMode"].ToString())
                .WithRollupHour(!data.Keys.Contains("rollupHour") || data["rollupHour"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["rollupHour"].ToString()))
                .WithAppleAppStore(!data.Keys.Contains("appleAppStore") || data["appleAppStore"] == null ? null : Gs2.Gs2Money2.Model.AppleAppStoreSubscriptionContent.FromJson(data["appleAppStore"]))
                .WithGooglePlay(!data.Keys.Contains("googlePlay") || data["googlePlay"] == null ? null : Gs2.Gs2Money2.Model.GooglePlaySubscriptionContent.FromJson(data["googlePlay"]))
                .WithCreatedAt(!data.Keys.Contains("createdAt") || data["createdAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["createdAt"].ToString()))
                .WithUpdatedAt(!data.Keys.Contains("updatedAt") || data["updatedAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["updatedAt"].ToString()))
                .WithRevision(!data.Keys.Contains("revision") || data["revision"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["revision"].ToString()));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["storeSubscriptionContentModelId"] = StoreSubscriptionContentModelId,
                ["name"] = Name,
                ["description"] = Description,
                ["metadata"] = Metadata,
                ["scheduleNamespaceId"] = ScheduleNamespaceId,
                ["triggerName"] = TriggerName,
                ["triggerStartMode"] = TriggerStartMode,
                ["reallocateSpanDays"] = ReallocateSpanDays,
                ["triggerExtendMode"] = TriggerExtendMode,
                ["rollupHour"] = RollupHour,
                ["appleAppStore"] = AppleAppStore?.ToJson(),
                ["googlePlay"] = GooglePlay?.ToJson(),
                ["createdAt"] = CreatedAt,
                ["updatedAt"] = UpdatedAt,
                ["revision"] = Revision,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (StoreSubscriptionContentModelId != null) {
                writer.WritePropertyName("storeSubscriptionContentModelId");
                writer.Write(StoreSubscriptionContentModelId.ToString());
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
            if (ScheduleNamespaceId != null) {
                writer.WritePropertyName("scheduleNamespaceId");
                writer.Write(ScheduleNamespaceId.ToString());
            }
            if (TriggerName != null) {
                writer.WritePropertyName("triggerName");
                writer.Write(TriggerName.ToString());
            }
            if (TriggerStartMode != null) {
                writer.WritePropertyName("triggerStartMode");
                writer.Write(TriggerStartMode.ToString());
            }
            if (ReallocateSpanDays != null) {
                writer.WritePropertyName("reallocateSpanDays");
                writer.Write((ReallocateSpanDays.ToString().Contains(".") ? (int)double.Parse(ReallocateSpanDays.ToString()) : int.Parse(ReallocateSpanDays.ToString())));
            }
            if (TriggerExtendMode != null) {
                writer.WritePropertyName("triggerExtendMode");
                writer.Write(TriggerExtendMode.ToString());
            }
            if (RollupHour != null) {
                writer.WritePropertyName("rollupHour");
                writer.Write((RollupHour.ToString().Contains(".") ? (int)double.Parse(RollupHour.ToString()) : int.Parse(RollupHour.ToString())));
            }
            if (AppleAppStore != null) {
                writer.WritePropertyName("appleAppStore");
                AppleAppStore.WriteJson(writer);
            }
            if (GooglePlay != null) {
                writer.WritePropertyName("googlePlay");
                GooglePlay.WriteJson(writer);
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
            var other = obj as StoreSubscriptionContentModelMaster;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type StoreSubscriptionContentModelMaster.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(StoreSubscriptionContentModelId, other.StoreSubscriptionContentModelId);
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
            diff = ModelComparer.Compare(ScheduleNamespaceId, other.ScheduleNamespaceId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(TriggerName, other.TriggerName);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(TriggerStartMode, other.TriggerStartMode);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ReallocateSpanDays, other.ReallocateSpanDays);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(TriggerExtendMode, other.TriggerExtendMode);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(RollupHour, other.RollupHour);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(AppleAppStore, other.AppleAppStore);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(GooglePlay, other.GooglePlay);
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
                if (StoreSubscriptionContentModelId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.storeSubscriptionContentModelId.error.tooLong"),
                    });
                }
            }
            {
                if (Name.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.name.error.tooLong"),
                    });
                }
            }
            {
                if (Description.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.description.error.tooLong"),
                    });
                }
            }
            {
                if (Metadata.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.metadata.error.tooLong"),
                    });
                }
            }
            {
                if (ScheduleNamespaceId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.scheduleNamespaceId.error.tooLong"),
                    });
                }
            }
            {
                if (TriggerName.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.triggerName.error.tooLong"),
                    });
                }
            }
            {
                switch (TriggerStartMode) {
                    case "renew":
                    case "keep":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.triggerStartMode.error.invalid"),
                        });
                }
            }
            {
                if (ReallocateSpanDays < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.reallocateSpanDays.error.invalid"),
                    });
                }
                if (ReallocateSpanDays > 365) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.reallocateSpanDays.error.invalid"),
                    });
                }
            }
            {
                switch (TriggerExtendMode) {
                    case "just":
                    case "rollupHour":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.triggerExtendMode.error.invalid"),
                        });
                }
            }
            if (TriggerExtendMode == "rollupHour") {
                if (RollupHour < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.rollupHour.error.invalid"),
                    });
                }
                if (RollupHour > 23) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.rollupHour.error.invalid"),
                    });
                }
            }
            {
            }
            {
            }
            {
                if (CreatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.createdAt.error.invalid"),
                    });
                }
                if (CreatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.createdAt.error.invalid"),
                    });
                }
            }
            {
                if (UpdatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.updatedAt.error.invalid"),
                    });
                }
                if (UpdatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.updatedAt.error.invalid"),
                    });
                }
            }
            {
                if (Revision < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.revision.error.invalid"),
                    });
                }
                if (Revision > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("storeSubscriptionContentModelMaster", "money2.storeSubscriptionContentModelMaster.revision.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new StoreSubscriptionContentModelMaster {
                StoreSubscriptionContentModelId = StoreSubscriptionContentModelId,
                Name = Name,
                Description = Description,
                Metadata = Metadata,
                ScheduleNamespaceId = ScheduleNamespaceId,
                TriggerName = TriggerName,
                TriggerStartMode = TriggerStartMode,
                ReallocateSpanDays = ReallocateSpanDays,
                TriggerExtendMode = TriggerExtendMode,
                RollupHour = RollupHour,
                AppleAppStore = AppleAppStore?.Clone() as Gs2.Gs2Money2.Model.AppleAppStoreSubscriptionContent,
                GooglePlay = GooglePlay?.Clone() as Gs2.Gs2Money2.Model.GooglePlaySubscriptionContent,
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt,
                Revision = Revision,
            };
        }
    }
}