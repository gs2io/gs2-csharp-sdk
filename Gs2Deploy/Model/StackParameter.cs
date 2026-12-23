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

namespace Gs2.Gs2Deploy.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class StackParameter : IComparable
	{
        public string Name { set; get; }
        public string Value { set; get; }
        public bool? UsePreviousValue { set; get; }
        public StackParameter WithName(string name) {
            this.Name = name;
            return this;
        }
        public StackParameter WithValue(string value) {
            this.Value = value;
            return this;
        }
        public StackParameter WithUsePreviousValue(bool? usePreviousValue) {
            this.UsePreviousValue = usePreviousValue;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static StackParameter FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new StackParameter()
                .WithName(!data.Keys.Contains("name") || data["name"] == null ? null : data["name"].ToString())
                .WithValue(!data.Keys.Contains("value") || data["value"] == null ? null : data["value"].ToString())
                .WithUsePreviousValue(!data.Keys.Contains("usePreviousValue") || data["usePreviousValue"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableBool(data["usePreviousValue"].ToString()));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["name"] = Name,
                ["value"] = Value,
                ["usePreviousValue"] = UsePreviousValue,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (Name != null) {
                writer.WritePropertyName("name");
                writer.Write(Name.ToString());
            }
            if (Value != null) {
                writer.WritePropertyName("value");
                writer.Write(Value.ToString());
            }
            if (UsePreviousValue != null) {
                writer.WritePropertyName("usePreviousValue");
                writer.Write(bool.Parse(UsePreviousValue.ToString()));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as StackParameter;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type StackParameter.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(Name, other.Name);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Value, other.Value);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(UsePreviousValue, other.UsePreviousValue);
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
                        new RequestError("stackParameter", "deploy.stackParameter.name.error.tooLong"),
                    });
                }
            }
            {
                if (Value.Length > 65536) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("stackParameter", "deploy.stackParameter.value.error.tooLong"),
                    });
                }
            }
            {
            }
        }

        public object Clone() {
            return new StackParameter {
                Name = Name,
                Value = Value,
                UsePreviousValue = UsePreviousValue,
            };
        }
    }
}