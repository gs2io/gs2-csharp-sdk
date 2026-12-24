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

namespace Gs2.Gs2Account.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public partial class Namespace : IComparable
	{
        public string NamespaceId { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        [Obsolete("This method is deprecated")]
        public Gs2.Gs2Account.Model.TransactionSetting TransactionSetting { set; get; }
        public Gs2.Gs2Account.Model.TransactionSettingV2 TransactionSettingV2 { set; get; }
        public bool? ChangePasswordIfTakeOver { set; get; }
        public bool? DifferentUserIdForLoginAndDataRetention { set; get; }
        public Gs2.Gs2Account.Model.ScriptSetting CreateAccountScript { set; get; }
        public Gs2.Gs2Account.Model.ScriptSetting AuthenticationScript { set; get; }
        public Gs2.Gs2Account.Model.ScriptSetting CreateTakeOverScript { set; get; }
        public Gs2.Gs2Account.Model.ScriptSetting DoTakeOverScript { set; get; }
        public Gs2.Gs2Account.Model.ScriptSetting BanScript { set; get; }
        public Gs2.Gs2Account.Model.ScriptSetting UnBanScript { set; get; }
        public Gs2.Gs2Account.Model.AccountDeletionSetting AccountDeletionSetting { set; get; }
        public Gs2.Gs2Account.Model.ScriptSetting RequestDeletionScript { set; get; }
        public Gs2.Gs2Account.Model.ScriptSetting CancelDeletionScript { set; get; }
        public Gs2.Gs2Account.Model.ScriptSetting ExecuteDeletionScript { set; get; }
        public Gs2.Gs2Account.Model.RevocationSetting RevocationSetting { set; get; }
        public Gs2.Gs2Account.Model.LogSetting LogSetting { set; get; }
        public long? CreatedAt { set; get; }
        public long? UpdatedAt { set; get; }
        public long? Revision { set; get; }
        public Namespace WithNamespaceId(string namespaceId) {
            this.NamespaceId = namespaceId;
            return this;
        }
        public Namespace WithName(string name) {
            this.Name = name;
            return this;
        }
        public Namespace WithDescription(string description) {
            this.Description = description;
            return this;
        }
        [Obsolete("This method is deprecated")]
        public Namespace WithTransactionSetting(Gs2.Gs2Account.Model.TransactionSetting transactionSetting) {
            this.TransactionSetting = transactionSetting;
            return this;
        }
        public Namespace WithTransactionSettingV2(Gs2.Gs2Account.Model.TransactionSettingV2 transactionSettingV2) {
            this.TransactionSettingV2 = transactionSettingV2;
            return this;
        }
        public Namespace WithChangePasswordIfTakeOver(bool? changePasswordIfTakeOver) {
            this.ChangePasswordIfTakeOver = changePasswordIfTakeOver;
            return this;
        }
        public Namespace WithDifferentUserIdForLoginAndDataRetention(bool? differentUserIdForLoginAndDataRetention) {
            this.DifferentUserIdForLoginAndDataRetention = differentUserIdForLoginAndDataRetention;
            return this;
        }
        public Namespace WithCreateAccountScript(Gs2.Gs2Account.Model.ScriptSetting createAccountScript) {
            this.CreateAccountScript = createAccountScript;
            return this;
        }
        public Namespace WithAuthenticationScript(Gs2.Gs2Account.Model.ScriptSetting authenticationScript) {
            this.AuthenticationScript = authenticationScript;
            return this;
        }
        public Namespace WithCreateTakeOverScript(Gs2.Gs2Account.Model.ScriptSetting createTakeOverScript) {
            this.CreateTakeOverScript = createTakeOverScript;
            return this;
        }
        public Namespace WithDoTakeOverScript(Gs2.Gs2Account.Model.ScriptSetting doTakeOverScript) {
            this.DoTakeOverScript = doTakeOverScript;
            return this;
        }
        public Namespace WithBanScript(Gs2.Gs2Account.Model.ScriptSetting banScript) {
            this.BanScript = banScript;
            return this;
        }
        public Namespace WithUnBanScript(Gs2.Gs2Account.Model.ScriptSetting unBanScript) {
            this.UnBanScript = unBanScript;
            return this;
        }
        public Namespace WithAccountDeletionSetting(Gs2.Gs2Account.Model.AccountDeletionSetting accountDeletionSetting) {
            this.AccountDeletionSetting = accountDeletionSetting;
            return this;
        }
        public Namespace WithRequestDeletionScript(Gs2.Gs2Account.Model.ScriptSetting requestDeletionScript) {
            this.RequestDeletionScript = requestDeletionScript;
            return this;
        }
        public Namespace WithCancelDeletionScript(Gs2.Gs2Account.Model.ScriptSetting cancelDeletionScript) {
            this.CancelDeletionScript = cancelDeletionScript;
            return this;
        }
        public Namespace WithExecuteDeletionScript(Gs2.Gs2Account.Model.ScriptSetting executeDeletionScript) {
            this.ExecuteDeletionScript = executeDeletionScript;
            return this;
        }
        public Namespace WithRevocationSetting(Gs2.Gs2Account.Model.RevocationSetting revocationSetting) {
            this.RevocationSetting = revocationSetting;
            return this;
        }
        public Namespace WithLogSetting(Gs2.Gs2Account.Model.LogSetting logSetting) {
            this.LogSetting = logSetting;
            return this;
        }
        public Namespace WithCreatedAt(long? createdAt) {
            this.CreatedAt = createdAt;
            return this;
        }
        public Namespace WithUpdatedAt(long? updatedAt) {
            this.UpdatedAt = updatedAt;
            return this;
        }
        public Namespace WithRevision(long? revision) {
            this.Revision = revision;
            return this;
        }

        private static System.Text.RegularExpressions.Regex _regionRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):account:(?<namespaceName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetRegionFromGrn(
            string grn
        )
        {
            var match = _regionRegex.Match(grn);
            if (!match.Success || !match.Groups["region"].Success)
            {
                return null;
            }
            return match.Groups["region"].Value;
        }

        private static System.Text.RegularExpressions.Regex _ownerIdRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):account:(?<namespaceName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetOwnerIdFromGrn(
            string grn
        )
        {
            var match = _ownerIdRegex.Match(grn);
            if (!match.Success || !match.Groups["ownerId"].Success)
            {
                return null;
            }
            return match.Groups["ownerId"].Value;
        }

        private static System.Text.RegularExpressions.Regex _namespaceNameRegex = new System.Text.RegularExpressions.Regex(
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):account:(?<namespaceName>.+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        public static string GetNamespaceNameFromGrn(
            string grn
        )
        {
            var match = _namespaceNameRegex.Match(grn);
            if (!match.Success || !match.Groups["namespaceName"].Success)
            {
                return null;
            }
            return match.Groups["namespaceName"].Value;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static Namespace FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            if (data.IsString) {
                data = JsonMapper.ToObject(data.ToString());
            }
            return new Namespace()
                .WithNamespaceId(!data.Keys.Contains("namespaceId") || data["namespaceId"] == null ? null : data["namespaceId"].ToString())
                .WithName(!data.Keys.Contains("name") || data["name"] == null ? null : data["name"].ToString())
                .WithDescription(!data.Keys.Contains("description") || data["description"] == null ? null : data["description"].ToString())
                .WithTransactionSetting(!data.Keys.Contains("transactionSetting") || data["transactionSetting"] == null ? null : Gs2.Gs2Account.Model.TransactionSetting.FromJson(data["transactionSetting"]))
                .WithTransactionSettingV2(!data.Keys.Contains("transactionSettingV2") || data["transactionSettingV2"] == null ? null : Gs2.Gs2Account.Model.TransactionSettingV2.FromJson(data["transactionSettingV2"]))
                .WithChangePasswordIfTakeOver(!data.Keys.Contains("changePasswordIfTakeOver") || data["changePasswordIfTakeOver"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableBool(data["changePasswordIfTakeOver"].ToString()))
                .WithDifferentUserIdForLoginAndDataRetention(!data.Keys.Contains("differentUserIdForLoginAndDataRetention") || data["differentUserIdForLoginAndDataRetention"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableBool(data["differentUserIdForLoginAndDataRetention"].ToString()))
                .WithCreateAccountScript(!data.Keys.Contains("createAccountScript") || data["createAccountScript"] == null ? null : Gs2.Gs2Account.Model.ScriptSetting.FromJson(data["createAccountScript"]))
                .WithAuthenticationScript(!data.Keys.Contains("authenticationScript") || data["authenticationScript"] == null ? null : Gs2.Gs2Account.Model.ScriptSetting.FromJson(data["authenticationScript"]))
                .WithCreateTakeOverScript(!data.Keys.Contains("createTakeOverScript") || data["createTakeOverScript"] == null ? null : Gs2.Gs2Account.Model.ScriptSetting.FromJson(data["createTakeOverScript"]))
                .WithDoTakeOverScript(!data.Keys.Contains("doTakeOverScript") || data["doTakeOverScript"] == null ? null : Gs2.Gs2Account.Model.ScriptSetting.FromJson(data["doTakeOverScript"]))
                .WithBanScript(!data.Keys.Contains("banScript") || data["banScript"] == null ? null : Gs2.Gs2Account.Model.ScriptSetting.FromJson(data["banScript"]))
                .WithUnBanScript(!data.Keys.Contains("unBanScript") || data["unBanScript"] == null ? null : Gs2.Gs2Account.Model.ScriptSetting.FromJson(data["unBanScript"]))
                .WithAccountDeletionSetting(!data.Keys.Contains("accountDeletionSetting") || data["accountDeletionSetting"] == null ? null : Gs2.Gs2Account.Model.AccountDeletionSetting.FromJson(data["accountDeletionSetting"]))
                .WithRequestDeletionScript(!data.Keys.Contains("requestDeletionScript") || data["requestDeletionScript"] == null ? null : Gs2.Gs2Account.Model.ScriptSetting.FromJson(data["requestDeletionScript"]))
                .WithCancelDeletionScript(!data.Keys.Contains("cancelDeletionScript") || data["cancelDeletionScript"] == null ? null : Gs2.Gs2Account.Model.ScriptSetting.FromJson(data["cancelDeletionScript"]))
                .WithExecuteDeletionScript(!data.Keys.Contains("executeDeletionScript") || data["executeDeletionScript"] == null ? null : Gs2.Gs2Account.Model.ScriptSetting.FromJson(data["executeDeletionScript"]))
                .WithRevocationSetting(!data.Keys.Contains("revocationSetting") || data["revocationSetting"] == null ? null : Gs2.Gs2Account.Model.RevocationSetting.FromJson(data["revocationSetting"]))
                .WithLogSetting(!data.Keys.Contains("logSetting") || data["logSetting"] == null ? null : Gs2.Gs2Account.Model.LogSetting.FromJson(data["logSetting"]))
                .WithCreatedAt(!data.Keys.Contains("createdAt") || data["createdAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["createdAt"].ToString()))
                .WithUpdatedAt(!data.Keys.Contains("updatedAt") || data["updatedAt"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["updatedAt"].ToString()))
                .WithRevision(!data.Keys.Contains("revision") || data["revision"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableLong(data["revision"].ToString()));
        }

        public JsonData ToJson()
        {
            return new JsonData {
                ["namespaceId"] = NamespaceId,
                ["name"] = Name,
                ["description"] = Description,
                ["transactionSettingV2"] = TransactionSettingV2?.ToJson(),
                ["changePasswordIfTakeOver"] = ChangePasswordIfTakeOver,
                ["differentUserIdForLoginAndDataRetention"] = DifferentUserIdForLoginAndDataRetention,
                ["createAccountScript"] = CreateAccountScript?.ToJson(),
                ["authenticationScript"] = AuthenticationScript?.ToJson(),
                ["createTakeOverScript"] = CreateTakeOverScript?.ToJson(),
                ["doTakeOverScript"] = DoTakeOverScript?.ToJson(),
                ["banScript"] = BanScript?.ToJson(),
                ["unBanScript"] = UnBanScript?.ToJson(),
                ["accountDeletionSetting"] = AccountDeletionSetting?.ToJson(),
                ["requestDeletionScript"] = RequestDeletionScript?.ToJson(),
                ["cancelDeletionScript"] = CancelDeletionScript?.ToJson(),
                ["executeDeletionScript"] = ExecuteDeletionScript?.ToJson(),
                ["revocationSetting"] = RevocationSetting?.ToJson(),
                ["logSetting"] = LogSetting?.ToJson(),
                ["createdAt"] = CreatedAt,
                ["updatedAt"] = UpdatedAt,
                ["revision"] = Revision,
            };
        }

        public void WriteJson(JsonWriter writer)
        {
            writer.WriteObjectStart();
            if (NamespaceId != null) {
                writer.WritePropertyName("namespaceId");
                writer.Write(NamespaceId.ToString());
            }
            if (Name != null) {
                writer.WritePropertyName("name");
                writer.Write(Name.ToString());
            }
            if (Description != null) {
                writer.WritePropertyName("description");
                writer.Write(Description.ToString());
            }
            if (TransactionSetting != null) {
                writer.WritePropertyName("transactionSetting");
                TransactionSetting.WriteJson(writer);
            }
            if (TransactionSettingV2 != null) {
                writer.WritePropertyName("transactionSettingV2");
                TransactionSettingV2.WriteJson(writer);
            }
            if (ChangePasswordIfTakeOver != null) {
                writer.WritePropertyName("changePasswordIfTakeOver");
                writer.Write(bool.Parse(ChangePasswordIfTakeOver.ToString()));
            }
            if (DifferentUserIdForLoginAndDataRetention != null) {
                writer.WritePropertyName("differentUserIdForLoginAndDataRetention");
                writer.Write(bool.Parse(DifferentUserIdForLoginAndDataRetention.ToString()));
            }
            if (CreateAccountScript != null) {
                writer.WritePropertyName("createAccountScript");
                CreateAccountScript.WriteJson(writer);
            }
            if (AuthenticationScript != null) {
                writer.WritePropertyName("authenticationScript");
                AuthenticationScript.WriteJson(writer);
            }
            if (CreateTakeOverScript != null) {
                writer.WritePropertyName("createTakeOverScript");
                CreateTakeOverScript.WriteJson(writer);
            }
            if (DoTakeOverScript != null) {
                writer.WritePropertyName("doTakeOverScript");
                DoTakeOverScript.WriteJson(writer);
            }
            if (BanScript != null) {
                writer.WritePropertyName("banScript");
                BanScript.WriteJson(writer);
            }
            if (UnBanScript != null) {
                writer.WritePropertyName("unBanScript");
                UnBanScript.WriteJson(writer);
            }
            if (AccountDeletionSetting != null) {
                writer.WritePropertyName("accountDeletionSetting");
                AccountDeletionSetting.WriteJson(writer);
            }
            if (RequestDeletionScript != null) {
                writer.WritePropertyName("requestDeletionScript");
                RequestDeletionScript.WriteJson(writer);
            }
            if (CancelDeletionScript != null) {
                writer.WritePropertyName("cancelDeletionScript");
                CancelDeletionScript.WriteJson(writer);
            }
            if (ExecuteDeletionScript != null) {
                writer.WritePropertyName("executeDeletionScript");
                ExecuteDeletionScript.WriteJson(writer);
            }
            if (RevocationSetting != null) {
                writer.WritePropertyName("revocationSetting");
                RevocationSetting.WriteJson(writer);
            }
            if (LogSetting != null) {
                writer.WritePropertyName("logSetting");
                LogSetting.WriteJson(writer);
            }
            if (CreatedAt != null) {
                writer.WritePropertyName("createdAt");
                writer.Write((CreatedAt.ToString().Contains(".") ? (long)double.Parse(CreatedAt.ToString()) : long.Parse(CreatedAt.ToString())));
            }
            if (UpdatedAt != null) {
                writer.WritePropertyName("updatedAt");
                writer.Write((UpdatedAt.ToString().Contains(".") ? (long)double.Parse(UpdatedAt.ToString()) : long.Parse(UpdatedAt.ToString())));
            }
            if (Revision != null) {
                writer.WritePropertyName("revision");
                writer.Write((Revision.ToString().Contains(".") ? (long)double.Parse(Revision.ToString()) : long.Parse(Revision.ToString())));
            }
            writer.WriteObjectEnd();
        }

        public int CompareTo(object obj)
        {
            var other = obj as Namespace;
            if (ReferenceEquals(other, null))
            {
                if (ReferenceEquals(obj, null))
                {
                    return 1;
                }
                throw new ArgumentException("Object must be of type Namespace.", nameof(obj));
            }
            var diff = 0;
            diff = ModelComparer.Compare(NamespaceId, other.NamespaceId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Name, other.Name);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Description, other.Description);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(TransactionSetting, other.TransactionSetting);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(TransactionSettingV2, other.TransactionSettingV2);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ChangePasswordIfTakeOver, other.ChangePasswordIfTakeOver);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(DifferentUserIdForLoginAndDataRetention, other.DifferentUserIdForLoginAndDataRetention);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CreateAccountScript, other.CreateAccountScript);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(AuthenticationScript, other.AuthenticationScript);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CreateTakeOverScript, other.CreateTakeOverScript);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(DoTakeOverScript, other.DoTakeOverScript);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(BanScript, other.BanScript);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(UnBanScript, other.UnBanScript);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(AccountDeletionSetting, other.AccountDeletionSetting);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(RequestDeletionScript, other.RequestDeletionScript);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CancelDeletionScript, other.CancelDeletionScript);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ExecuteDeletionScript, other.ExecuteDeletionScript);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(RevocationSetting, other.RevocationSetting);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(LogSetting, other.LogSetting);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CreatedAt, other.CreatedAt);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(UpdatedAt, other.UpdatedAt);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(Revision, other.Revision);
            if (diff != 0)
            {
                return diff;
            }
            return 0;
        }

        public void Validate() {
            {
                if (NamespaceId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "account.namespace.namespaceId.error.tooLong"),
                    });
                }
            }
            {
                if (Name.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "account.namespace.name.error.tooLong"),
                    });
                }
            }
            {
                if (Description.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "account.namespace.description.error.tooLong"),
                    });
                }
            }
            {
            }
            {
            }
            {
            }
            {
            }
            {
            }
            {
            }
            {
            }
            {
            }
            {
            }
            {
            }
            {
            }
            {
            }
            {
            }
            {
            }
            {
            }
            {
                if (CreatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "account.namespace.createdAt.error.invalid"),
                    });
                }
                if (CreatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "account.namespace.createdAt.error.invalid"),
                    });
                }
            }
            {
                if (UpdatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "account.namespace.updatedAt.error.invalid"),
                    });
                }
                if (UpdatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "account.namespace.updatedAt.error.invalid"),
                    });
                }
            }
            {
                if (Revision < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "account.namespace.revision.error.invalid"),
                    });
                }
                if (Revision > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "account.namespace.revision.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new Namespace {
                NamespaceId = NamespaceId,
                Name = Name,
                Description = Description,
                TransactionSetting = TransactionSetting?.Clone() as Gs2.Gs2Account.Model.TransactionSetting,
                TransactionSettingV2 = TransactionSettingV2?.Clone() as Gs2.Gs2Account.Model.TransactionSettingV2,
                ChangePasswordIfTakeOver = ChangePasswordIfTakeOver,
                DifferentUserIdForLoginAndDataRetention = DifferentUserIdForLoginAndDataRetention,
                CreateAccountScript = CreateAccountScript?.Clone() as Gs2.Gs2Account.Model.ScriptSetting,
                AuthenticationScript = AuthenticationScript?.Clone() as Gs2.Gs2Account.Model.ScriptSetting,
                CreateTakeOverScript = CreateTakeOverScript?.Clone() as Gs2.Gs2Account.Model.ScriptSetting,
                DoTakeOverScript = DoTakeOverScript?.Clone() as Gs2.Gs2Account.Model.ScriptSetting,
                BanScript = BanScript?.Clone() as Gs2.Gs2Account.Model.ScriptSetting,
                UnBanScript = UnBanScript?.Clone() as Gs2.Gs2Account.Model.ScriptSetting,
                AccountDeletionSetting = AccountDeletionSetting?.Clone() as Gs2.Gs2Account.Model.AccountDeletionSetting,
                RequestDeletionScript = RequestDeletionScript?.Clone() as Gs2.Gs2Account.Model.ScriptSetting,
                CancelDeletionScript = CancelDeletionScript?.Clone() as Gs2.Gs2Account.Model.ScriptSetting,
                ExecuteDeletionScript = ExecuteDeletionScript?.Clone() as Gs2.Gs2Account.Model.ScriptSetting,
                RevocationSetting = RevocationSetting?.Clone() as Gs2.Gs2Account.Model.RevocationSetting,
                LogSetting = LogSetting?.Clone() as Gs2.Gs2Account.Model.LogSetting,
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt,
                Revision = Revision,
            };
        }
    }
}