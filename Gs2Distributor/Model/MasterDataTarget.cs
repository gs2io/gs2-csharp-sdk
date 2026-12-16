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

namespace Gs2.Gs2Distributor.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class MasterDataTarget : IComparable
	{
        public string Service { set; get; }
        public string NamespaceName { set; get; }
        public MasterDataTarget WithService(string service) {
            this.Service = service;
            return this;
        }
        public MasterDataTarget WithNamespaceName(string namespaceName) {
            this.NamespaceName = namespaceName;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static MasterDataTarget FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new MasterDataTarget()
                .WithService(!data.Keys.Contains("service") || data["service"] == null ? null : data["service"].ToString())
                .WithNamespaceName(!data.Keys.Contains("namespaceName") || data["namespaceName"] == null ? null : data["namespaceName"].ToString());
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["service"] = Service,
                ["namespaceName"] = NamespaceName,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (Service != null) {
                writer.WritePropertyName("service");
                writer.Write(Service.ToString());
            }
            if (NamespaceName != null) {
                writer.WritePropertyName("namespaceName");
                writer.Write(NamespaceName.ToString());
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as MasterDataTarget;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type MasterDataTarget.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(Service, other.Service);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(NamespaceName, other.NamespaceName);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                if (Service.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("masterDataTarget", "distributor.masterDataTarget.service.error.tooLong"),
                    });
                }
            }
            {
                if (NamespaceName.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("masterDataTarget", "distributor.masterDataTarget.namespaceName.error.tooLong"),
                    });
                }
            }
        }

        public object Clone() {
            return new MasterDataTarget {
                Service = Service,
                NamespaceName = NamespaceName,
            };
        }
    }
}