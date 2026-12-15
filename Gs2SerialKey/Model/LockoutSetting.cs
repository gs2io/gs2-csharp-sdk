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

namespace Gs2.Gs2SerialKey.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class LockoutSetting : IComparable
	{
        public int? MaxFailedAttempts { set; get; }
        public int? CountingPeriodMinutes { set; get; }
        public int? LockoutMinutes { set; get; }
        public LockoutSetting WithMaxFailedAttempts(int? maxFailedAttempts) {
            this.MaxFailedAttempts = maxFailedAttempts;
            return this;
        }
        public LockoutSetting WithCountingPeriodMinutes(int? countingPeriodMinutes) {
            this.CountingPeriodMinutes = countingPeriodMinutes;
            return this;
        }
        public LockoutSetting WithLockoutMinutes(int? lockoutMinutes) {
            this.LockoutMinutes = lockoutMinutes;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static LockoutSetting FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new LockoutSetting()
                .WithMaxFailedAttempts(!data.Keys.Contains("maxFailedAttempts") || data["maxFailedAttempts"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["maxFailedAttempts"].ToString()))
                .WithCountingPeriodMinutes(!data.Keys.Contains("countingPeriodMinutes") || data["countingPeriodMinutes"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["countingPeriodMinutes"].ToString()))
                .WithLockoutMinutes(!data.Keys.Contains("lockoutMinutes") || data["lockoutMinutes"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["lockoutMinutes"].ToString()));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["maxFailedAttempts"] = MaxFailedAttempts,
                ["countingPeriodMinutes"] = CountingPeriodMinutes,
                ["lockoutMinutes"] = LockoutMinutes,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (MaxFailedAttempts != null) {
                writer.WritePropertyName("maxFailedAttempts");
                writer.Write((MaxFailedAttempts.ToString().Contains(".") ? (int)double.Parse(MaxFailedAttempts.ToString()) : int.Parse(MaxFailedAttempts.ToString())));
            }
            if (CountingPeriodMinutes != null) {
                writer.WritePropertyName("countingPeriodMinutes");
                writer.Write((CountingPeriodMinutes.ToString().Contains(".") ? (int)double.Parse(CountingPeriodMinutes.ToString()) : int.Parse(CountingPeriodMinutes.ToString())));
            }
            if (LockoutMinutes != null) {
                writer.WritePropertyName("lockoutMinutes");
                writer.Write((LockoutMinutes.ToString().Contains(".") ? (int)double.Parse(LockoutMinutes.ToString()) : int.Parse(LockoutMinutes.ToString())));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as LockoutSetting;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type LockoutSetting.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(MaxFailedAttempts, other.MaxFailedAttempts);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CountingPeriodMinutes, other.CountingPeriodMinutes);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(LockoutMinutes, other.LockoutMinutes);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                if (MaxFailedAttempts < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("lockoutSetting", "serialKey.lockoutSetting.maxFailedAttempts.error.invalid"),
                    });
                }
                if (MaxFailedAttempts > 1000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("lockoutSetting", "serialKey.lockoutSetting.maxFailedAttempts.error.invalid"),
                    });
                }
            }
            {
                if (CountingPeriodMinutes < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("lockoutSetting", "serialKey.lockoutSetting.countingPeriodMinutes.error.invalid"),
                    });
                }
                if (CountingPeriodMinutes > 1440) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("lockoutSetting", "serialKey.lockoutSetting.countingPeriodMinutes.error.invalid"),
                    });
                }
            }
            {
                if (LockoutMinutes < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("lockoutSetting", "serialKey.lockoutSetting.lockoutMinutes.error.invalid"),
                    });
                }
                if (LockoutMinutes > 10080) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("lockoutSetting", "serialKey.lockoutSetting.lockoutMinutes.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new LockoutSetting {
                MaxFailedAttempts = MaxFailedAttempts,
                CountingPeriodMinutes = CountingPeriodMinutes,
                LockoutMinutes = LockoutMinutes,
            };
        }
    }
}