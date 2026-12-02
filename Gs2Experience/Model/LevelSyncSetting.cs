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
	public partial class LevelSyncSetting : IComparable
	{
        public int? SourceCount { set; get; }
        public int? InitialCapacity { set; get; }
        public int? MaxCapacity { set; get; }
        public string ExceedRankCap { set; get; }
        public LevelSyncSetting WithSourceCount(int? sourceCount) {
            this.SourceCount = sourceCount;
            return this;
        }
        public LevelSyncSetting WithInitialCapacity(int? initialCapacity) {
            this.InitialCapacity = initialCapacity;
            return this;
        }
        public LevelSyncSetting WithMaxCapacity(int? maxCapacity) {
            this.MaxCapacity = maxCapacity;
            return this;
        }
        public LevelSyncSetting WithExceedRankCap(string exceedRankCap) {
            this.ExceedRankCap = exceedRankCap;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static LevelSyncSetting FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new LevelSyncSetting()
                .WithSourceCount(!data.Keys.Contains("sourceCount") || data["sourceCount"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["sourceCount"].ToString()))
                .WithInitialCapacity(!data.Keys.Contains("initialCapacity") || data["initialCapacity"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["initialCapacity"].ToString()))
                .WithMaxCapacity(!data.Keys.Contains("maxCapacity") || data["maxCapacity"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["maxCapacity"].ToString()))
                .WithExceedRankCap(!data.Keys.Contains("exceedRankCap") || data["exceedRankCap"] == null ? null : data["exceedRankCap"].ToString());
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["sourceCount"] = SourceCount,
                ["initialCapacity"] = InitialCapacity,
                ["maxCapacity"] = MaxCapacity,
                ["exceedRankCap"] = ExceedRankCap,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (SourceCount != null) {
                writer.WritePropertyName("sourceCount");
                writer.Write((SourceCount.ToString().Contains(".") ? (int)double.Parse(SourceCount.ToString()) : int.Parse(SourceCount.ToString())));
            }
            if (InitialCapacity != null) {
                writer.WritePropertyName("initialCapacity");
                writer.Write((InitialCapacity.ToString().Contains(".") ? (int)double.Parse(InitialCapacity.ToString()) : int.Parse(InitialCapacity.ToString())));
            }
            if (MaxCapacity != null) {
                writer.WritePropertyName("maxCapacity");
                writer.Write((MaxCapacity.ToString().Contains(".") ? (int)double.Parse(MaxCapacity.ToString()) : int.Parse(MaxCapacity.ToString())));
            }
            if (ExceedRankCap != null) {
                writer.WritePropertyName("exceedRankCap");
                writer.Write(ExceedRankCap.ToString());
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as LevelSyncSetting;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type LevelSyncSetting.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(SourceCount, other.SourceCount);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(InitialCapacity, other.InitialCapacity);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(MaxCapacity, other.MaxCapacity);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ExceedRankCap, other.ExceedRankCap);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                if (SourceCount < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSyncSetting", "experience.levelSyncSetting.sourceCount.error.invalid"),
                    });
                }
                if (SourceCount > 50) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSyncSetting", "experience.levelSyncSetting.sourceCount.error.invalid"),
                    });
                }
            }
            {
                if (InitialCapacity < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSyncSetting", "experience.levelSyncSetting.initialCapacity.error.invalid"),
                    });
                }
                if (InitialCapacity > 50) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSyncSetting", "experience.levelSyncSetting.initialCapacity.error.invalid"),
                    });
                }
            }
            {
                if (MaxCapacity < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSyncSetting", "experience.levelSyncSetting.maxCapacity.error.invalid"),
                    });
                }
                if (MaxCapacity > 50) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("levelSyncSetting", "experience.levelSyncSetting.maxCapacity.error.invalid"),
                    });
                }
            }
            {
                switch (ExceedRankCap) {
                    case "enable":
                    case "disable":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("levelSyncSetting", "experience.levelSyncSetting.exceedRankCap.error.invalid"),
                        });
                }
            }
        }

        public object Clone() {
            return new LevelSyncSetting {
                SourceCount = SourceCount,
                InitialCapacity = InitialCapacity,
                MaxCapacity = MaxCapacity,
                ExceedRankCap = ExceedRankCap,
            };
        }
    }
}