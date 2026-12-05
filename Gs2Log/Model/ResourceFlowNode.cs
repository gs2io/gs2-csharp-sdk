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
	public partial class ResourceFlowNode : IComparable
	{
        public int? Column { set; get; }
        public string Kind { set; get; }
        public string Key { set; get; }
        public ResourceFlowNode WithColumn(int? column) {
            this.Column = column;
            return this;
        }
        public ResourceFlowNode WithKind(string kind) {
            this.Kind = kind;
            return this;
        }
        public ResourceFlowNode WithKey(string key) {
            this.Key = key;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static ResourceFlowNode FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new ResourceFlowNode()
                .WithColumn(!data.Keys.Contains("column") || data["column"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["column"].ToString()))
                .WithKind(!data.Keys.Contains("kind") || data["kind"] == null ? null : data["kind"].ToString())
                .WithKey(!data.Keys.Contains("key") || data["key"] == null ? null : data["key"].ToString());
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["column"] = Column,
                ["kind"] = Kind,
                ["key"] = Key,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (Column != null) {
                writer.WritePropertyName("column");
                writer.Write((Column.ToString().Contains(".") ? (int)double.Parse(Column.ToString()) : int.Parse(Column.ToString())));
            }
            if (Kind != null) {
                writer.WritePropertyName("kind");
                writer.Write(Kind.ToString());
            }
            if (Key != null) {
                writer.WritePropertyName("key");
                writer.Write(Key.ToString());
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as ResourceFlowNode;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type ResourceFlowNode.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(Column, other.Column);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Kind, other.Kind);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Key, other.Key);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                if (Column < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowNode", "log.resourceFlowNode.column.error.invalid"),
                    });
                }
                if (Column > 4) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowNode", "log.resourceFlowNode.column.error.invalid"),
                    });
                }
            }
            {
                switch (Kind) {
                    case "pivot":
                    case "resource":
                    case "process":
                    case "resourceGroup":
                    case "processGroup":
                    case "other":
                    case "nothing":
                    case "balance":
                    case "context":
                    case "contextGroup":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("resourceFlowNode", "log.resourceFlowNode.kind.error.invalid"),
                        });
                }
            }
            {
                if (Key.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowNode", "log.resourceFlowNode.key.error.tooLong"),
                    });
                }
            }
        }

        public object Clone() {
            return new ResourceFlowNode {
                Column = Column,
                Kind = Kind,
                Key = Key,
            };
        }
    }
}