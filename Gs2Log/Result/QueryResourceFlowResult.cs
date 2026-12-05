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

namespace Gs2.Gs2Log.Result
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	public class QueryResourceFlowResult : IResult
	{
        public Gs2.Gs2Log.Model.ResourceFlowNode[] Nodes { set; get; }
        public Gs2.Gs2Log.Model.ResourceFlowLink[] Links { set; get; }
        public Gs2.Gs2Log.Model.ResourceFlowTrigger[] Triggers { set; get; }
        public double? Acquired { set; get; }
        public double? Consumed { set; get; }
        public long? Units { set; get; }
        public ResultMetadata Metadata { set; get; }

        public QueryResourceFlowResult WithNodes(Gs2.Gs2Log.Model.ResourceFlowNode[] nodes) {
            this.Nodes = nodes;
            return this;
        }

        public QueryResourceFlowResult WithLinks(Gs2.Gs2Log.Model.ResourceFlowLink[] links) {
            this.Links = links;
            return this;
        }

        public QueryResourceFlowResult WithTriggers(Gs2.Gs2Log.Model.ResourceFlowTrigger[] triggers) {
            this.Triggers = triggers;
            return this;
        }

        public QueryResourceFlowResult WithAcquired(double? acquired) {
            this.Acquired = acquired;
            return this;
        }

        public QueryResourceFlowResult WithConsumed(double? consumed) {
            this.Consumed = consumed;
            return this;
        }

        public QueryResourceFlowResult WithUnits(long? units) {
            this.Units = units;
            return this;
        }

        public QueryResourceFlowResult WithMetadata(ResultMetadata metadata) {
            this.Metadata = metadata;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static QueryResourceFlowResult FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new QueryResourceFlowResult()
                .WithNodes(!data.Keys.Contains("nodes") || data["nodes"] == null || !data["nodes"].IsArray ? null : data["nodes"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2Log.Model.ResourceFlowNode.FromJson(v);
                }).ToArray())
                .WithLinks(!data.Keys.Contains("links") || data["links"] == null || !data["links"].IsArray ? null : data["links"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2Log.Model.ResourceFlowLink.FromJson(v);
                }).ToArray())
                .WithTriggers(!data.Keys.Contains("triggers") || data["triggers"] == null || !data["triggers"].IsArray ? null : data["triggers"].Cast<JsonData>().Select(v => {
                    return Gs2.Gs2Log.Model.ResourceFlowTrigger.FromJson(v);
                }).ToArray())
                .WithAcquired(!data.Keys.Contains("acquired") || data["acquired"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableDouble(data["acquired"].ToString()))
                .WithConsumed(!data.Keys.Contains("consumed") || data["consumed"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableDouble(data["consumed"].ToString()))
                .WithUnits(!data.Keys.Contains("units") || data["units"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["units"].ToString()))
                .WithMetadata(!data.Keys.Contains("metadata") || data["metadata"] == null ? null : ResultMetadata.FromJson(data["metadata"]));
        }

        public JsonData ToJson()
        {
            JsonData nodesJsonData = null;
            if (Nodes != null && Nodes.Length > 0)
            {
                nodesJsonData = new JsonData();
                foreach (var node in Nodes)
                {
                    nodesJsonData.Add(node.ToJson());
                }
            }
            JsonData linksJsonData = null;
            if (Links != null && Links.Length > 0)
            {
                linksJsonData = new JsonData();
                foreach (var link in Links)
                {
                    linksJsonData.Add(link.ToJson());
                }
            }
            JsonData triggersJsonData = null;
            if (Triggers != null && Triggers.Length > 0)
            {
                triggersJsonData = new JsonData();
                foreach (var trigger in Triggers)
                {
                    triggersJsonData.Add(trigger.ToJson());
                }
            }
            return new JsonData {
                ["nodes"] = nodesJsonData,
                ["links"] = linksJsonData,
                ["triggers"] = triggersJsonData,
                ["acquired"] = Acquired,
                ["consumed"] = Consumed,
                ["units"] = Units,
                ["metadata"] = Metadata?.ToJson(),
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (Nodes != null) {
                writer.WritePropertyName("nodes");
                writer.WriteArrayStart();
                foreach (var node in Nodes)
                {
                    if (node != null) {
                        node.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            if (Links != null) {
                writer.WritePropertyName("links");
                writer.WriteArrayStart();
                foreach (var link in Links)
                {
                    if (link != null) {
                        link.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            if (Triggers != null) {
                writer.WritePropertyName("triggers");
                writer.WriteArrayStart();
                foreach (var trigger in Triggers)
                {
                    if (trigger != null) {
                        trigger.WriteJson(writer);
                    }
                }
                writer.WriteArrayEnd();
            }
            if (Acquired != null) {
                writer.WritePropertyName("acquired");
                writer.Write(double.Parse(Acquired.ToString()));
            }
            if (Consumed != null) {
                writer.WritePropertyName("consumed");
                writer.Write(double.Parse(Consumed.ToString()));
            }
            if (Units != null) {
                writer.WritePropertyName("units");
                writer.Write((Units.ToString().Contains(".") ? (long)double.Parse(Units.ToString()) : long.Parse(Units.ToString())));
            }
            if (Metadata != null) {
                writer.WritePropertyName("metadata");
                Metadata.WriteJson(writer);
            }
            writer.WriteObjectEnd();
        }
    }
}