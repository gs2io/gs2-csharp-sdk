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
	public partial class ResourceFlowLink : IComparable
	{
        public int? Source { set; get; }
        public int? Target { set; get; }
        public double? Value { set; get; }
        public long? Units { set; get; }
        public double? Amount { set; get; }
        public ResourceFlowLink WithSource(int? source) {
            this.Source = source;
            return this;
        }
        public ResourceFlowLink WithTarget(int? target) {
            this.Target = target;
            return this;
        }
        public ResourceFlowLink WithValue(double? value) {
            this.Value = value;
            return this;
        }
        public ResourceFlowLink WithUnits(long? units) {
            this.Units = units;
            return this;
        }
        public ResourceFlowLink WithAmount(double? amount) {
            this.Amount = amount;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static ResourceFlowLink FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new ResourceFlowLink()
                .WithSource(!data.Keys.Contains("source") || data["source"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["source"].ToString()))
                .WithTarget(!data.Keys.Contains("target") || data["target"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["target"].ToString()))
                .WithValue(!data.Keys.Contains("value") || data["value"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableDouble(data["value"].ToString()))
                .WithUnits(!data.Keys.Contains("units") || data["units"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["units"].ToString()))
                .WithAmount(!data.Keys.Contains("amount") || data["amount"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableDouble(data["amount"].ToString()));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["source"] = Source,
                ["target"] = Target,
                ["value"] = Value,
                ["units"] = Units,
                ["amount"] = Amount,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (Source != null) {
                writer.WritePropertyName("source");
                writer.Write((Source.ToString().Contains(".") ? (int)double.Parse(Source.ToString()) : int.Parse(Source.ToString())));
            }
            if (Target != null) {
                writer.WritePropertyName("target");
                writer.Write((Target.ToString().Contains(".") ? (int)double.Parse(Target.ToString()) : int.Parse(Target.ToString())));
            }
            if (Value != null) {
                writer.WritePropertyName("value");
                writer.Write(double.Parse(Value.ToString()));
            }
            if (Units != null) {
                writer.WritePropertyName("units");
                writer.Write((Units.ToString().Contains(".") ? (long)double.Parse(Units.ToString()) : long.Parse(Units.ToString())));
            }
            if (Amount != null) {
                writer.WritePropertyName("amount");
                writer.Write(double.Parse(Amount.ToString()));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as ResourceFlowLink;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type ResourceFlowLink.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(Source, other.Source);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Target, other.Target);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Value, other.Value);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Units, other.Units);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Amount, other.Amount);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                if (Source < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowLink", "log.resourceFlowLink.source.error.invalid"),
                    });
                }
                if (Source > 1000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowLink", "log.resourceFlowLink.source.error.invalid"),
                    });
                }
            }
            {
                if (Target < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowLink", "log.resourceFlowLink.target.error.invalid"),
                    });
                }
                if (Target > 1000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowLink", "log.resourceFlowLink.target.error.invalid"),
                    });
                }
            }
            {
                if (Value < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowLink", "log.resourceFlowLink.value.error.invalid"),
                    });
                }
                if (Value > 281474976710654) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowLink", "log.resourceFlowLink.value.error.invalid"),
                    });
                }
            }
            {
                if (Units < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowLink", "log.resourceFlowLink.units.error.invalid"),
                    });
                }
                if (Units > 281474976710654) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowLink", "log.resourceFlowLink.units.error.invalid"),
                    });
                }
            }
            {
                if (Amount < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowLink", "log.resourceFlowLink.amount.error.invalid"),
                    });
                }
                if (Amount > 281474976710654) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("resourceFlowLink", "log.resourceFlowLink.amount.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new ResourceFlowLink {
                Source = Source,
                Target = Target,
                Value = Value,
                Units = Units,
                Amount = Amount,
            };
        }
    }
}