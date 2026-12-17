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

namespace Gs2.Gs2Version.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class Maintenance : IComparable
	{
        public string Name { set; get; }
        public string Metadata { set; get; }
        public bool? StopsAllApis { set; get; }
        public long? EndAt { set; get; }
        public Maintenance WithName(string name) {
            this.Name = name;
            return this;
        }
        public Maintenance WithMetadata(string metadata) {
            this.Metadata = metadata;
            return this;
        }
        public Maintenance WithStopsAllApis(bool? stopsAllApis) {
            this.StopsAllApis = stopsAllApis;
            return this;
        }
        public Maintenance WithEndAt(long? endAt) {
            this.EndAt = endAt;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static Maintenance FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new Maintenance()
                .WithName(!data.Keys.Contains("name") || data["name"] == null ? null : data["name"].ToString())
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : data["metadata"].ToString())
                .WithStopsAllApis(!data.Keys.Contains("stopsAllApis") || data["stopsAllApis"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableBool(data["stopsAllApis"].ToString()))
                .WithEndAt(!data.Keys.Contains("endAt") || data["endAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["endAt"].ToString()));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["name"] = Name,
                ["metadata"] = Metadata,
                ["stopsAllApis"] = StopsAllApis,
                ["endAt"] = EndAt,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (Name != null) {
                writer.WritePropertyName("name");
                writer.Write(Name.ToString());
            }
            if (Metadata != null) {
                writer.WritePropertyName("metadata");
                writer.Write(Metadata.ToString());
            }
            if (StopsAllApis != null) {
                writer.WritePropertyName("stopsAllApis");
                writer.Write(bool.Parse(StopsAllApis.ToString()));
            }
            if (EndAt != null) {
                writer.WritePropertyName("endAt");
                writer.Write((EndAt.ToString().Contains(".") ? (long)double.Parse(EndAt.ToString()) : long.Parse(EndAt.ToString())));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as Maintenance;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type Maintenance.", nameof(obj));
            }
            var diff = 0;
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
            diff = ModelComparer.Compare(StopsAllApis, other.StopsAllApis);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(EndAt, other.EndAt);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                if (Name.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("maintenance", "version.maintenance.name.error.tooLong"),
                    });
                }
            }
            {
                if (Metadata.Length > 2048) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("maintenance", "version.maintenance.metadata.error.tooLong"),
                    });
                }
            }
            {
            }
            {
                if (EndAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("maintenance", "version.maintenance.endAt.error.invalid"),
                    });
                }
                if (EndAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("maintenance", "version.maintenance.endAt.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new Maintenance {
                Name = Name,
                Metadata = Metadata,
                StopsAllApis = StopsAllApis,
                EndAt = EndAt,
            };
        }
    }
}