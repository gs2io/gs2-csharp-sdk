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
using Gs2.Gs2Log.Model;
using Gs2.Util.LitJson;

#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2Log.Request
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	public class QueryResourceFlowRequest : Gs2Request<QueryResourceFlowRequest>
	{
         public string NamespaceName { set; get; } = null!;
         public long? Begin { set; get; } = null!;
         public long? End { set; get; } = null!;
         public string PivotType { set; get; } = null!;
         public string PivotKey { set; get; } = null!;
         public int? MaxNodesPerColumn { set; get; } = null!;
        public QueryResourceFlowRequest WithNamespaceName(string namespaceName) {
            this.NamespaceName = namespaceName;
            return this;
        }
        public QueryResourceFlowRequest WithBegin(long? begin) {
            this.Begin = begin;
            return this;
        }
        public QueryResourceFlowRequest WithEnd(long? end) {
            this.End = end;
            return this;
        }
        public QueryResourceFlowRequest WithPivotType(string pivotType) {
            this.PivotType = pivotType;
            return this;
        }
        public QueryResourceFlowRequest WithPivotKey(string pivotKey) {
            this.PivotKey = pivotKey;
            return this;
        }
        public QueryResourceFlowRequest WithMaxNodesPerColumn(int? maxNodesPerColumn) {
            this.MaxNodesPerColumn = maxNodesPerColumn;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static QueryResourceFlowRequest FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new QueryResourceFlowRequest()
                .WithNamespaceName(!data.Keys.Contains("namespaceName") || data["namespaceName"] == null ? null : data["namespaceName"].ToString())
                .WithBegin(!data.Keys.Contains("begin") || data["begin"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["begin"].ToString()))
                .WithEnd(!data.Keys.Contains("end") || data["end"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["end"].ToString()))
                .WithPivotType(!data.Keys.Contains("pivotType") || data["pivotType"] == null ? null : data["pivotType"].ToString())
                .WithPivotKey(!data.Keys.Contains("pivotKey") || data["pivotKey"] == null ? null : data["pivotKey"].ToString())
                .WithMaxNodesPerColumn(!data.Keys.Contains("maxNodesPerColumn") || data["maxNodesPerColumn"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["maxNodesPerColumn"].ToString()));
        }

        public override JsonData ToJson()
        {
            return new JsonData {
                ["namespaceName"] = NamespaceName,
                ["begin"] = Begin,
                ["end"] = End,
                ["pivotType"] = PivotType,
                ["pivotKey"] = PivotKey,
                ["maxNodesPerColumn"] = MaxNodesPerColumn,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (NamespaceName != null) {
                writer.WritePropertyName("namespaceName");
                writer.Write(NamespaceName.ToString());
            }
            if (Begin != null) {
                writer.WritePropertyName("begin");
                writer.Write((Begin.ToString().Contains(".") ? (long)double.Parse(Begin.ToString()) : long.Parse(Begin.ToString())));
            }
            if (End != null) {
                writer.WritePropertyName("end");
                writer.Write((End.ToString().Contains(".") ? (long)double.Parse(End.ToString()) : long.Parse(End.ToString())));
            }
            if (PivotType != null) {
                writer.WritePropertyName("pivotType");
                writer.Write(PivotType.ToString());
            }
            if (PivotKey != null) {
                writer.WritePropertyName("pivotKey");
                writer.Write(PivotKey.ToString());
            }
            if (MaxNodesPerColumn != null) {
                writer.WritePropertyName("maxNodesPerColumn");
                writer.Write((MaxNodesPerColumn.ToString().Contains(".") ? (int)double.Parse(MaxNodesPerColumn.ToString()) : int.Parse(MaxNodesPerColumn.ToString())));
            }
            writer.WriteObjectEnd();
        }

        public override string UniqueKey() {
            var key = "";
            key += NamespaceName + ":";
            key += Begin + ":";
            key += End + ":";
            key += PivotType + ":";
            key += PivotKey + ":";
            key += MaxNodesPerColumn + ":";
            return key;
        }
    }
}