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
using Gs2.Core.Control;
using Gs2.Core.Model;
using Gs2.Gs2Distributor.Model;
using Gs2.Util.LitJson;

#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2Distributor.Request
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	public class DescribeMasterDataRequest : Gs2Request<DescribeMasterDataRequest>
	{
         public Gs2.Gs2Distributor.Model.MasterDataTarget[] Targets { set; get; } = null!;
         public string PageToken { set; get; } = null!;
        public DescribeMasterDataRequest WithTargets(Gs2.Gs2Distributor.Model.MasterDataTarget[] targets) {
            this.Targets = targets;
            return this;
        }
        public DescribeMasterDataRequest WithPageToken(string pageToken) {
            this.PageToken = pageToken;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static DescribeMasterDataRequest FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new DescribeMasterDataRequest()
                .WithTargets(!data.Keys.Contains("targets") || data["targets"] == null || !data["targets"].IsArray ? null : data["targets"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2Distributor.Model.MasterDataTarget.FromJson(v);
                }).ToArray())
                .WithPageToken(!data.Keys.Contains("pageToken") || data["pageToken"] == null ? null : data["pageToken"].ToString());
        }

        public override JsonData ToJson()
        {
            JsonData targetsJsonData = null;
            if (Targets != null && Targets.Length > 0)
            {
                targetsJsonData = new JsonData();
                foreach (var target in Targets)
                {
                    targetsJsonData.Add(target.ToJson());
                }
            }
            return new JsonData {
                ["targets"] = targetsJsonData,
                ["pageToken"] = PageToken,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (Targets != null) {
                writer.WritePropertyName("targets");
                writer.WriteArrayStart();
                foreach (var target in Targets)
                {
                    if (target != null) {
                        target.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            if (PageToken != null) {
                writer.WritePropertyName("pageToken");
                writer.Write(PageToken.ToString());
            }
            writer.WriteObjectEnd();
        }

        public override string UniqueKey() {
            var key = "";
            key += Targets + ":";
            key += PageToken + ":";
            return key;
        }
    }
}