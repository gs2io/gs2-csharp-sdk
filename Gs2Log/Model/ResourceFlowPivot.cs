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

namespace Gs2.Gs2Log.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class ResourceFlowPivot : IComparable
	{
        public string PivotType { set; get; }
        public string Key { set; get; }
        public long? Units { set; get; }
        public ResourceFlowPivot WithPivotType(string pivotType) {
            this.PivotType = pivotType;
            return this;
        }
        public ResourceFlowPivot WithKey(string key) {
            this.Key = key;
            return this;
        }
        public ResourceFlowPivot WithUnits(long? units) {
            this.Units = units;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static ResourceFlowPivot FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new ResourceFlowPivot()
                .WithPivotType(!data.Keys.Contains("pivotType") || data["pivotType"] == null ? null : data["pivotType"].ToString())
                .WithKey(!data.Keys.Contains("key") || data["key"] == null ? null : data["key"].ToString())
                .WithUnits(!data.Keys.Contains("units") || data["units"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["units"].ToString()));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["pivotType"] = PivotType,
                ["key"] = Key,
                ["units"] = Units,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (PivotType != null) {
                writer.WritePropertyName("pivotType");
                writer.Write(PivotType.ToString());
            }
            if (Key != null) {
                writer.WritePropertyName("key");
                writer.Write(Key.ToString());
            }
            if (Units != null) {
                writer.WritePropertyName("units");
                writer.Write((Units.ToString().Contains(".") ? (long)double.Parse(Units.ToString()) : long.Parse(Units.ToString())));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as ResourceFlowPivot;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type ResourceFlowPivot.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(PivotType, other.PivotType);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Key, other.Key);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Units, other.Units);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                switch (PivotType) {
                    case "resource":
                    case "process":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("resourceFlowPivot", "log.resourceFlowPivot.pivotType.error.invalid"),
                        });
                }
            }
            {
                if (Key.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowPivot", "log.resourceFlowPivot.key.error.tooLong"),
                    });
                }
            }
            {
                if (Units < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowPivot", "log.resourceFlowPivot.units.error.invalid"),
                    });
                }
                if (Units > 281474976710654) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowPivot", "log.resourceFlowPivot.units.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new ResourceFlowPivot {
                PivotType = PivotType,
                Key = Key,
                Units = Units,
            };
        }
    }
}