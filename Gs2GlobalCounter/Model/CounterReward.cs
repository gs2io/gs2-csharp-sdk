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

namespace Gs2.Gs2GlobalCounter.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class CounterReward : IComparable
	{
        public long? Threshold { set; get; }
        public Gs2.Core.Model.AcquireAction[] AcquireActions { set; get; }
        public long? MinimumContribution { set; get; }
        public CounterReward WithThreshold(long? threshold) {
            this.Threshold = threshold;
            return this;
        }
        public CounterReward WithAcquireActions(Gs2.Core.Model.AcquireAction[] acquireActions) {
            this.AcquireActions = acquireActions;
            return this;
        }
        public CounterReward WithMinimumContribution(long? minimumContribution) {
            this.MinimumContribution = minimumContribution;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static CounterReward FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new CounterReward()
                .WithThreshold(!data.Keys.Contains("threshold") || data["threshold"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["threshold"].ToString()))
                .WithAcquireActions(!data.Keys.Contains("acquireActions") || data["acquireActions"] == null || !data["acquireActions"].IsArray ? null : data["acquireActions"].Cast<JsonData>().Select(v => {
                    return Gs2.Core.Model.AcquireAction.FromJson(v);
                }).ToArray())
                .WithMinimumContribution(!data.Keys.Contains("minimumContribution") || data["minimumContribution"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["minimumContribution"].ToString()));
        }

        public JsonData ToJson()
        {
            JsonData acquireActionsJsonData = null;
            if (AcquireActions != null && AcquireActions.Length > 0)
            {
                acquireActionsJsonData = new JsonData();
                foreach (var acquireAction in AcquireActions)
                {
                    acquireActionsJsonData.Add(acquireAction.ToJson());
                }
            }
            return new JsonData {
                ["threshold"] = Threshold,
                ["acquireActions"] = acquireActionsJsonData,
                ["minimumContribution"] = MinimumContribution,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (Threshold != null) {
                writer.WritePropertyName("threshold");
                writer.Write((Threshold.ToString().Contains(".") ? (long)double.Parse(Threshold.ToString()) : long.Parse(Threshold.ToString())));
            }
            if (AcquireActions != null) {
                writer.WritePropertyName("acquireActions");
                writer.WriteArrayStart();
                foreach (var acquireAction in AcquireActions)
                {
                    if (acquireAction != null) {
                        acquireAction.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            if (MinimumContribution != null) {
                writer.WritePropertyName("minimumContribution");
                writer.Write((MinimumContribution.ToString().Contains(".") ? (long)double.Parse(MinimumContribution.ToString()) : long.Parse(MinimumContribution.ToString())));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as CounterReward;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type CounterReward.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(Threshold, other.Threshold);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.CompareArray(AcquireActions, other.AcquireActions);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(MinimumContribution, other.MinimumContribution);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                if (Threshold < 1) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterReward", "globalCounter.counterReward.threshold.error.invalid"),
                    });
                }
                if (Threshold > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterReward", "globalCounter.counterReward.threshold.error.invalid"),
                    });
                }
            }
            {
                if (AcquireActions.Length > 100) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterReward", "globalCounter.counterReward.acquireActions.error.tooMany"),
                    });
                }
            }
            {
                if (MinimumContribution < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterReward", "globalCounter.counterReward.minimumContribution.error.invalid"),
                    });
                }
                if (MinimumContribution > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("counterReward", "globalCounter.counterReward.minimumContribution.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new CounterReward {
                Threshold = Threshold,
                AcquireActions = AcquireActions?.Clone() as Gs2.Core.Model.AcquireAction[],
                MinimumContribution = MinimumContribution,
            };
        }
    }
}