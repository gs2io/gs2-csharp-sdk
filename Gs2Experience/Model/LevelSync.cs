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

namespace Gs2.Gs2Experience.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class LevelSync : IComparable
	{
        public string LevelSyncId { set; get; }
        public string ExperienceName { set; get; }
        public string UserId { set; get; }
        public string[] PropertyIds { set; get; }
        public int? Capacity { set; get; }
        public long? SyncRankValue { set; get; }
        public long? CreatedAt { set; get; }
        public long? UpdatedAt { set; get; }
        public long? Revision { set; get; }
        public LevelSync WithLevelSyncId(string levelSyncId) {
            this.LevelSyncId = levelSyncId;
            return this;
        }
        public LevelSync WithExperienceName(string experienceName) {
            this.ExperienceName = experienceName;
            return this;
        }
        public LevelSync WithUserId(string userId) {
            this.UserId = userId;
            return this;
        }
        public LevelSync WithPropertyIds(string[] propertyIds) {
            this.PropertyIds = propertyIds;
            return this;
        }
        public LevelSync WithCapacity(int? capacity) {
            this.Capacity = capacity;
            return this;
        }
        public LevelSync WithSyncRankValue(long? syncRankValue) {
            this.SyncRankValue = syncRankValue;
            return this;
        }
        public LevelSync WithCreatedAt(long? createdAt) {
            this.CreatedAt = createdAt;
            return this;
        }
        public LevelSync WithUpdatedAt(long? updatedAt) {
            this.UpdatedAt = updatedAt;
            return this;
        }
        public LevelSync WithRevision(long? revision) {
            this.Revision = revision;
            return this;
        }

        private static System.Text.RegularExpressions.Regex _regionRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):experience:(?<namespaceName>.+):user:(?<userId>.+):levelSync:(?<experienceName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):experience:(?<namespaceName>.+):user:(?<userId>.+):levelSync:(?<experienceName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):experience:(?<namespaceName>.+):user:(?<userId>.+):levelSync:(?<experienceName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):experience:(?<namespaceName>.+):user:(?<userId>.+):levelSync:(?<experienceName>.+)",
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

        private static System.Text.RegularExpressions.Regex _experienceNameRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):experience:(?<namespaceName>.+):user:(?<userId>.+):levelSync:(?<experienceName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetExperienceNameFromGrn(
            string grn
        )
        {
            var match = _experienceNameRegex.Match(grn);
            if (!match.Success || !match.Groups["experienceName"].Success)
            {
                return null;
            }
            return match.Groups["experienceName"].Value;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static LevelSync FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new LevelSync()
                .WithLevelSyncId(!data.Keys.Contains("levelSyncId") || data["levelSyncId"] == null ? null : data["levelSyncId"].ToString())
                .WithExperienceName(!data.Keys.Contains("experienceName") || data["experienceName"] == null ? null : data["experienceName"].ToString())
                .WithUserId(!data.Keys.Contains("userId") || data["userId"] == null ? null : data["userId"].ToString())
                .WithPropertyIds(!data.Keys.Contains("propertyIds") || data["propertyIds"] == null || !data["propertyIds"].IsArray ? null : data["propertyIds"].Cast<JsonData>().Select(v => {
                    return v.ToString();
                }).ToArray())
                .WithCapacity(!data.Keys.Contains("capacity") || data["capacity"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["capacity"].ToString()))
                .WithSyncRankValue(!data.Keys.Contains("syncRankValue") || data["syncRankValue"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["syncRankValue"].ToString()))
                .WithCreatedAt(!data.Keys.Contains("createdAt") || data["createdAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["createdAt"].ToString()))
                .WithUpdatedAt(!data.Keys.Contains("updatedAt") || data["updatedAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["updatedAt"].ToString()))
                .WithRevision(!data.Keys.Contains("revision") || data["revision"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["revision"].ToString()));
        }

        public JsonData ToJson()
        {
            JsonData propertyIdsJsonData = null;
            if (PropertyIds != null && PropertyIds.Length > 0)
            {
                propertyIdsJsonData = new JsonData();
                foreach (var propertyId in PropertyIds)
                {
                    propertyIdsJsonData.Add(propertyId);
                }
            }
            return new JsonData {
                ["levelSyncId"] = LevelSyncId,
                ["experienceName"] = ExperienceName,
                ["userId"] = UserId,
                ["propertyIds"] = propertyIdsJsonData,
                ["capacity"] = Capacity,
                ["syncRankValue"] = SyncRankValue,
                ["createdAt"] = CreatedAt,
                ["updatedAt"] = UpdatedAt,
                ["revision"] = Revision,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (LevelSyncId != null) {
                writer.WritePropertyName("levelSyncId");
                writer.Write(LevelSyncId.ToString());
            }
            if (ExperienceName != null) {
                writer.WritePropertyName("experienceName");
                writer.Write(ExperienceName.ToString());
            }
            if (UserId != null) {
                writer.WritePropertyName("userId");
                writer.Write(UserId.ToString());
            }
            if (PropertyIds != null) {
                writer.WritePropertyName("propertyIds");
                writer.WriteArrayStart();
                foreach (var propertyId in PropertyIds)
                {
                    if (propertyId != null) {
                        writer.Write(propertyId.ToString());
                    }
                }
                writer.WriteArrayEnd();
            }
            if (Capacity != null) {
                writer.WritePropertyName("capacity");
                writer.Write((Capacity.ToString().Contains(".") ? (int)double.Parse(Capacity.ToString()) : int.Parse(Capacity.ToString())));
            }
            if (SyncRankValue != null) {
                writer.WritePropertyName("syncRankValue");
                writer.Write((SyncRankValue.ToString().Contains(".") ? (long)double.Parse(SyncRankValue.ToString()) : long.Parse(SyncRankValue.ToString())));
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
            var other = obj as LevelSync;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type LevelSync.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(LevelSyncId, other.LevelSyncId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ExperienceName, other.ExperienceName);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(UserId, other.UserId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.CompareArray(PropertyIds, other.PropertyIds);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Capacity, other.Capacity);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(SyncRankValue, other.SyncRankValue);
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
                if (LevelSyncId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.levelSyncId.error.tooLong"),
                    });
                }
            }
            {
                if (ExperienceName.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.experienceName.error.tooLong"),
                    });
                }
            }
            {
                if (UserId.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.userId.error.tooLong"),
                    });
                }
            }
            {
                if (PropertyIds.Length > 100) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.propertyIds.error.tooMany"),
                    });
                }
            }
            {
                if (Capacity < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.capacity.error.invalid"),
                    });
                }
                if (Capacity > 2147483646) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.capacity.error.invalid"),
                    });
                }
            }
            {
                if (SyncRankValue < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.syncRankValue.error.invalid"),
                    });
                }
                if (SyncRankValue > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.syncRankValue.error.invalid"),
                    });
                }
            }
            {
                if (CreatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.createdAt.error.invalid"),
                    });
                }
                if (CreatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.createdAt.error.invalid"),
                    });
                }
            }
            {
                if (UpdatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.updatedAt.error.invalid"),
                    });
                }
                if (UpdatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.updatedAt.error.invalid"),
                    });
                }
            }
            {
                if (Revision < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.revision.error.invalid"),
                    });
                }
                if (Revision > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSync", "experience.levelSync.revision.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new LevelSync {
                LevelSyncId = LevelSyncId,
                ExperienceName = ExperienceName,
                UserId = UserId,
                PropertyIds = PropertyIds?.Clone() as string[],
                Capacity = Capacity,
                SyncRankValue = SyncRankValue,
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt,
                Revision = Revision,
            };
        }
    }
}