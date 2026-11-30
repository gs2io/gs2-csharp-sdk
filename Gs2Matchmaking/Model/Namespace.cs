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

namespace Gs2.Gs2Matchmaking.Model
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
        public Gs2.Gs2Matchmaking.Model.TransactionSetting TransactionSetting { set; get; }
        public Gs2.Gs2Matchmaking.Model.TransactionSettingV2 TransactionSettingV2 { set; get; }
        public bool? EnableRating { set; get; }
        public string EnableDisconnectDetection { set; get; }
        public int? DisconnectDetectionTimeoutSeconds { set; get; }
        public string CreateGatheringTriggerType { set; get; }
        public string CreateGatheringTriggerRealtimeNamespaceId { set; get; }
        public string CreateGatheringTriggerScriptId { set; get; }
        public string CompleteMatchmakingTriggerType { set; get; }
        public string CompleteMatchmakingTriggerRealtimeNamespaceId { set; get; }
        public string CompleteMatchmakingTriggerScriptId { set; get; }
        public string EnableCollaborateSeasonRating { set; get; }
        public string CollaborateSeasonRatingNamespaceId { set; get; }
        public int? CollaborateSeasonRatingTtl { set; get; }
        public string EnableCollaborateChat { set; get; }
        public string CollaborateChatNamespaceId { set; get; }
        public Gs2.Gs2Matchmaking.Model.ScriptSetting ChangeRatingScript { set; get; }
        public Gs2.Gs2Matchmaking.Model.NotificationSetting JoinNotification { set; get; }
        public Gs2.Gs2Matchmaking.Model.NotificationSetting LeaveNotification { set; get; }
        public Gs2.Gs2Matchmaking.Model.NotificationSetting CompleteNotification { set; get; }
        public Gs2.Gs2Matchmaking.Model.NotificationSetting ChangeRatingNotification { set; get; }
        public Gs2.Gs2Matchmaking.Model.LogSetting LogSetting { set; get; }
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
        public Namespace WithTransactionSetting(Gs2.Gs2Matchmaking.Model.TransactionSetting transactionSetting) {
            this.TransactionSetting = transactionSetting;
            return this;
        }
        public Namespace WithTransactionSettingV2(Gs2.Gs2Matchmaking.Model.TransactionSettingV2 transactionSettingV2) {
            this.TransactionSettingV2 = transactionSettingV2;
            return this;
        }
        public Namespace WithEnableRating(bool? enableRating) {
            this.EnableRating = enableRating;
            return this;
        }
        public Namespace WithEnableDisconnectDetection(string enableDisconnectDetection) {
            this.EnableDisconnectDetection = enableDisconnectDetection;
            return this;
        }
        public Namespace WithDisconnectDetectionTimeoutSeconds(int? disconnectDetectionTimeoutSeconds) {
            this.DisconnectDetectionTimeoutSeconds = disconnectDetectionTimeoutSeconds;
            return this;
        }
        public Namespace WithCreateGatheringTriggerType(string createGatheringTriggerType) {
            this.CreateGatheringTriggerType = createGatheringTriggerType;
            return this;
        }
        public Namespace WithCreateGatheringTriggerRealtimeNamespaceId(string createGatheringTriggerRealtimeNamespaceId) {
            this.CreateGatheringTriggerRealtimeNamespaceId = createGatheringTriggerRealtimeNamespaceId;
            return this;
        }
        public Namespace WithCreateGatheringTriggerScriptId(string createGatheringTriggerScriptId) {
            this.CreateGatheringTriggerScriptId = createGatheringTriggerScriptId;
            return this;
        }
        public Namespace WithCompleteMatchmakingTriggerType(string completeMatchmakingTriggerType) {
            this.CompleteMatchmakingTriggerType = completeMatchmakingTriggerType;
            return this;
        }
        public Namespace WithCompleteMatchmakingTriggerRealtimeNamespaceId(string completeMatchmakingTriggerRealtimeNamespaceId) {
            this.CompleteMatchmakingTriggerRealtimeNamespaceId = completeMatchmakingTriggerRealtimeNamespaceId;
            return this;
        }
        public Namespace WithCompleteMatchmakingTriggerScriptId(string completeMatchmakingTriggerScriptId) {
            this.CompleteMatchmakingTriggerScriptId = completeMatchmakingTriggerScriptId;
            return this;
        }
        public Namespace WithEnableCollaborateSeasonRating(string enableCollaborateSeasonRating) {
            this.EnableCollaborateSeasonRating = enableCollaborateSeasonRating;
            return this;
        }
        public Namespace WithCollaborateSeasonRatingNamespaceId(string collaborateSeasonRatingNamespaceId) {
            this.CollaborateSeasonRatingNamespaceId = collaborateSeasonRatingNamespaceId;
            return this;
        }
        public Namespace WithCollaborateSeasonRatingTtl(int? collaborateSeasonRatingTtl) {
            this.CollaborateSeasonRatingTtl = collaborateSeasonRatingTtl;
            return this;
        }
        public Namespace WithEnableCollaborateChat(string enableCollaborateChat) {
            this.EnableCollaborateChat = enableCollaborateChat;
            return this;
        }
        public Namespace WithCollaborateChatNamespaceId(string collaborateChatNamespaceId) {
            this.CollaborateChatNamespaceId = collaborateChatNamespaceId;
            return this;
        }
        public Namespace WithChangeRatingScript(Gs2.Gs2Matchmaking.Model.ScriptSetting changeRatingScript) {
            this.ChangeRatingScript = changeRatingScript;
            return this;
        }
        public Namespace WithJoinNotification(Gs2.Gs2Matchmaking.Model.NotificationSetting joinNotification) {
            this.JoinNotification = joinNotification;
            return this;
        }
        public Namespace WithLeaveNotification(Gs2.Gs2Matchmaking.Model.NotificationSetting leaveNotification) {
            this.LeaveNotification = leaveNotification;
            return this;
        }
        public Namespace WithCompleteNotification(Gs2.Gs2Matchmaking.Model.NotificationSetting completeNotification) {
            this.CompleteNotification = completeNotification;
            return this;
        }
        public Namespace WithChangeRatingNotification(Gs2.Gs2Matchmaking.Model.NotificationSetting changeRatingNotification) {
            this.ChangeRatingNotification = changeRatingNotification;
            return this;
        }
        public Namespace WithLogSetting(Gs2.Gs2Matchmaking.Model.LogSetting logSetting) {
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):matchmaking:(?<namespaceName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):matchmaking:(?<namespaceName>.+)",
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
                @"grn:gs2:(?<region>.+):(?<ownerId>.+):matchmaking:(?<namespaceName>.+)",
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
                .WithTransactionSetting(!data.Keys.Contains("transactionSetting") || data["transactionSetting"] == null ? null : Gs2.Gs2Matchmaking.Model.TransactionSetting.FromJson(data["transactionSetting"]))
                .WithTransactionSettingV2(!data.Keys.Contains("transactionSettingV2") || data["transactionSettingV2"] == null ? null : Gs2.Gs2Matchmaking.Model.TransactionSettingV2.FromJson(data["transactionSettingV2"]))
                .WithEnableRating(!data.Keys.Contains("enableRating") || data["enableRating"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableBool(data["enableRating"].ToString()))
                .WithEnableDisconnectDetection(!data.Keys.Contains("enableDisconnectDetection") || data["enableDisconnectDetection"] == null ? null : data["enableDisconnectDetection"].ToString())
                .WithDisconnectDetectionTimeoutSeconds(!data.Keys.Contains("disconnectDetectionTimeoutSeconds") || data["disconnectDetectionTimeoutSeconds"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["disconnectDetectionTimeoutSeconds"].ToString()))
                .WithCreateGatheringTriggerType(!data.Keys.Contains("createGatheringTriggerType") || data["createGatheringTriggerType"] == null ? null : data["createGatheringTriggerType"].ToString())
                .WithCreateGatheringTriggerRealtimeNamespaceId(!data.Keys.Contains("createGatheringTriggerRealtimeNamespaceId") || data["createGatheringTriggerRealtimeNamespaceId"] == null ? null : data["createGatheringTriggerRealtimeNamespaceId"].ToString())
                .WithCreateGatheringTriggerScriptId(!data.Keys.Contains("createGatheringTriggerScriptId") || data["createGatheringTriggerScriptId"] == null ? null : data["createGatheringTriggerScriptId"].ToString())
                .WithCompleteMatchmakingTriggerType(!data.Keys.Contains("completeMatchmakingTriggerType") || data["completeMatchmakingTriggerType"] == null ? null : data["completeMatchmakingTriggerType"].ToString())
                .WithCompleteMatchmakingTriggerRealtimeNamespaceId(!data.Keys.Contains("completeMatchmakingTriggerRealtimeNamespaceId") || data["completeMatchmakingTriggerRealtimeNamespaceId"] == null ? null : data["completeMatchmakingTriggerRealtimeNamespaceId"].ToString())
                .WithCompleteMatchmakingTriggerScriptId(!data.Keys.Contains("completeMatchmakingTriggerScriptId") || data["completeMatchmakingTriggerScriptId"] == null ? null : data["completeMatchmakingTriggerScriptId"].ToString())
                .WithEnableCollaborateSeasonRating(!data.Keys.Contains("enableCollaborateSeasonRating") || data["enableCollaborateSeasonRating"] == null ? null : data["enableCollaborateSeasonRating"].ToString())
                .WithCollaborateSeasonRatingNamespaceId(!data.Keys.Contains("collaborateSeasonRatingNamespaceId") || data["collaborateSeasonRatingNamespaceId"] == null ? null : data["collaborateSeasonRatingNamespaceId"].ToString())
                .WithCollaborateSeasonRatingTtl(!data.Keys.Contains("collaborateSeasonRatingTtl") || data["collaborateSeasonRatingTtl"] == null ? null : Gs2.Core.Util.JsonValue.ToNullableInt(data["collaborateSeasonRatingTtl"].ToString()))
                .WithEnableCollaborateChat(!data.Keys.Contains("enableCollaborateChat") || data["enableCollaborateChat"] == null ? null : data["enableCollaborateChat"].ToString())
                .WithCollaborateChatNamespaceId(!data.Keys.Contains("collaborateChatNamespaceId") || data["collaborateChatNamespaceId"] == null ? null : data["collaborateChatNamespaceId"].ToString())
                .WithChangeRatingScript(!data.Keys.Contains("changeRatingScript") || data["changeRatingScript"] == null ? null : Gs2.Gs2Matchmaking.Model.ScriptSetting.FromJson(data["changeRatingScript"]))
                .WithJoinNotification(!data.Keys.Contains("joinNotification") || data["joinNotification"] == null ? null : Gs2.Gs2Matchmaking.Model.NotificationSetting.FromJson(data["joinNotification"]))
                .WithLeaveNotification(!data.Keys.Contains("leaveNotification") || data["leaveNotification"] == null ? null : Gs2.Gs2Matchmaking.Model.NotificationSetting.FromJson(data["leaveNotification"]))
                .WithCompleteNotification(!data.Keys.Contains("completeNotification") || data["completeNotification"] == null ? null : Gs2.Gs2Matchmaking.Model.NotificationSetting.FromJson(data["completeNotification"]))
                .WithChangeRatingNotification(!data.Keys.Contains("changeRatingNotification") || data["changeRatingNotification"] == null ? null : Gs2.Gs2Matchmaking.Model.NotificationSetting.FromJson(data["changeRatingNotification"]))
                .WithLogSetting(!data.Keys.Contains("logSetting") || data["logSetting"] == null ? null : Gs2.Gs2Matchmaking.Model.LogSetting.FromJson(data["logSetting"]))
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
                ["enableRating"] = EnableRating,
                ["enableDisconnectDetection"] = EnableDisconnectDetection,
                ["disconnectDetectionTimeoutSeconds"] = DisconnectDetectionTimeoutSeconds,
                ["createGatheringTriggerType"] = CreateGatheringTriggerType,
                ["createGatheringTriggerRealtimeNamespaceId"] = CreateGatheringTriggerRealtimeNamespaceId,
                ["createGatheringTriggerScriptId"] = CreateGatheringTriggerScriptId,
                ["completeMatchmakingTriggerType"] = CompleteMatchmakingTriggerType,
                ["completeMatchmakingTriggerRealtimeNamespaceId"] = CompleteMatchmakingTriggerRealtimeNamespaceId,
                ["completeMatchmakingTriggerScriptId"] = CompleteMatchmakingTriggerScriptId,
                ["enableCollaborateSeasonRating"] = EnableCollaborateSeasonRating,
                ["collaborateSeasonRatingNamespaceId"] = CollaborateSeasonRatingNamespaceId,
                ["collaborateSeasonRatingTtl"] = CollaborateSeasonRatingTtl,
                ["enableCollaborateChat"] = EnableCollaborateChat,
                ["collaborateChatNamespaceId"] = CollaborateChatNamespaceId,
                ["changeRatingScript"] = ChangeRatingScript?.ToJson(),
                ["joinNotification"] = JoinNotification?.ToJson(),
                ["leaveNotification"] = LeaveNotification?.ToJson(),
                ["completeNotification"] = CompleteNotification?.ToJson(),
                ["changeRatingNotification"] = ChangeRatingNotification?.ToJson(),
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
            if (EnableRating != null) {
                writer.WritePropertyName("enableRating");
                writer.Write(bool.Parse(EnableRating.ToString()));
            }
            if (EnableDisconnectDetection != null) {
                writer.WritePropertyName("enableDisconnectDetection");
                writer.Write(EnableDisconnectDetection.ToString());
            }
            if (DisconnectDetectionTimeoutSeconds != null) {
                writer.WritePropertyName("disconnectDetectionTimeoutSeconds");
                writer.Write((DisconnectDetectionTimeoutSeconds.ToString().Contains(".") ? (int)double.Parse(DisconnectDetectionTimeoutSeconds.ToString()) : int.Parse(DisconnectDetectionTimeoutSeconds.ToString())));
            }
            if (CreateGatheringTriggerType != null) {
                writer.WritePropertyName("createGatheringTriggerType");
                writer.Write(CreateGatheringTriggerType.ToString());
            }
            if (CreateGatheringTriggerRealtimeNamespaceId != null) {
                writer.WritePropertyName("createGatheringTriggerRealtimeNamespaceId");
                writer.Write(CreateGatheringTriggerRealtimeNamespaceId.ToString());
            }
            if (CreateGatheringTriggerScriptId != null) {
                writer.WritePropertyName("createGatheringTriggerScriptId");
                writer.Write(CreateGatheringTriggerScriptId.ToString());
            }
            if (CompleteMatchmakingTriggerType != null) {
                writer.WritePropertyName("completeMatchmakingTriggerType");
                writer.Write(CompleteMatchmakingTriggerType.ToString());
            }
            if (CompleteMatchmakingTriggerRealtimeNamespaceId != null) {
                writer.WritePropertyName("completeMatchmakingTriggerRealtimeNamespaceId");
                writer.Write(CompleteMatchmakingTriggerRealtimeNamespaceId.ToString());
            }
            if (CompleteMatchmakingTriggerScriptId != null) {
                writer.WritePropertyName("completeMatchmakingTriggerScriptId");
                writer.Write(CompleteMatchmakingTriggerScriptId.ToString());
            }
            if (EnableCollaborateSeasonRating != null) {
                writer.WritePropertyName("enableCollaborateSeasonRating");
                writer.Write(EnableCollaborateSeasonRating.ToString());
            }
            if (CollaborateSeasonRatingNamespaceId != null) {
                writer.WritePropertyName("collaborateSeasonRatingNamespaceId");
                writer.Write(CollaborateSeasonRatingNamespaceId.ToString());
            }
            if (CollaborateSeasonRatingTtl != null) {
                writer.WritePropertyName("collaborateSeasonRatingTtl");
                writer.Write((CollaborateSeasonRatingTtl.ToString().Contains(".") ? (int)double.Parse(CollaborateSeasonRatingTtl.ToString()) : int.Parse(CollaborateSeasonRatingTtl.ToString())));
            }
            if (EnableCollaborateChat != null) {
                writer.WritePropertyName("enableCollaborateChat");
                writer.Write(EnableCollaborateChat.ToString());
            }
            if (CollaborateChatNamespaceId != null) {
                writer.WritePropertyName("collaborateChatNamespaceId");
                writer.Write(CollaborateChatNamespaceId.ToString());
            }
            if (ChangeRatingScript != null) {
                writer.WritePropertyName("changeRatingScript");
                ChangeRatingScript.WriteJson(writer);
            }
            if (JoinNotification != null) {
                writer.WritePropertyName("joinNotification");
                JoinNotification.WriteJson(writer);
            }
            if (LeaveNotification != null) {
                writer.WritePropertyName("leaveNotification");
                LeaveNotification.WriteJson(writer);
            }
            if (CompleteNotification != null) {
                writer.WritePropertyName("completeNotification");
                CompleteNotification.WriteJson(writer);
            }
            if (ChangeRatingNotification != null) {
                writer.WritePropertyName("changeRatingNotification");
                ChangeRatingNotification.WriteJson(writer);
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
            diff = ModelComparer.Compare(EnableRating, other.EnableRating);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(EnableDisconnectDetection, other.EnableDisconnectDetection);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(DisconnectDetectionTimeoutSeconds, other.DisconnectDetectionTimeoutSeconds);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CreateGatheringTriggerType, other.CreateGatheringTriggerType);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CreateGatheringTriggerRealtimeNamespaceId, other.CreateGatheringTriggerRealtimeNamespaceId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CreateGatheringTriggerScriptId, other.CreateGatheringTriggerScriptId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CompleteMatchmakingTriggerType, other.CompleteMatchmakingTriggerType);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CompleteMatchmakingTriggerRealtimeNamespaceId, other.CompleteMatchmakingTriggerRealtimeNamespaceId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CompleteMatchmakingTriggerScriptId, other.CompleteMatchmakingTriggerScriptId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(EnableCollaborateSeasonRating, other.EnableCollaborateSeasonRating);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CollaborateSeasonRatingNamespaceId, other.CollaborateSeasonRatingNamespaceId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CollaborateSeasonRatingTtl, other.CollaborateSeasonRatingTtl);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(EnableCollaborateChat, other.EnableCollaborateChat);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CollaborateChatNamespaceId, other.CollaborateChatNamespaceId);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ChangeRatingScript, other.ChangeRatingScript);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(JoinNotification, other.JoinNotification);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(LeaveNotification, other.LeaveNotification);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(CompleteNotification, other.CompleteNotification);
            if (diff != 0)
            {
                return diff;
            }
            diff = ModelComparer.Compare(ChangeRatingNotification, other.ChangeRatingNotification);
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
                        new RequestError("namespace", "matchmaking.namespace.namespaceId.error.tooLong"),
                    });
                }
            }
            {
                if (Name.Length > 128) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.name.error.tooLong"),
                    });
                }
            }
            {
                if (Description.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.description.error.tooLong"),
                    });
                }
            }
            {
            }
            {
            }
            {
                switch (EnableDisconnectDetection) {
                    case "disable":
                    case "enable":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("namespace", "matchmaking.namespace.enableDisconnectDetection.error.invalid"),
                        });
                }
            }
            if (EnableDisconnectDetection == "enable") {
                if (DisconnectDetectionTimeoutSeconds < 15) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.disconnectDetectionTimeoutSeconds.error.invalid"),
                    });
                }
                if (DisconnectDetectionTimeoutSeconds > 600) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.disconnectDetectionTimeoutSeconds.error.invalid"),
                    });
                }
            }
            {
                switch (CreateGatheringTriggerType) {
                    case "none":
                    case "gs2_realtime":
                    case "gs2_script":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("namespace", "matchmaking.namespace.createGatheringTriggerType.error.invalid"),
                        });
                }
            }
            if (CreateGatheringTriggerType == "gs2_realtime") {
                if (CreateGatheringTriggerRealtimeNamespaceId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.createGatheringTriggerRealtimeNamespaceId.error.tooLong"),
                    });
                }
            }
            if (CreateGatheringTriggerType == "gs2_script") {
                if (CreateGatheringTriggerScriptId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.createGatheringTriggerScriptId.error.tooLong"),
                    });
                }
            }
            {
                switch (CompleteMatchmakingTriggerType) {
                    case "none":
                    case "gs2_realtime":
                    case "gs2_script":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("namespace", "matchmaking.namespace.completeMatchmakingTriggerType.error.invalid"),
                        });
                }
            }
            if (CompleteMatchmakingTriggerType == "gs2_realtime") {
                if (CompleteMatchmakingTriggerRealtimeNamespaceId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.completeMatchmakingTriggerRealtimeNamespaceId.error.tooLong"),
                    });
                }
            }
            if (CompleteMatchmakingTriggerType == "gs2_script") {
                if (CompleteMatchmakingTriggerScriptId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.completeMatchmakingTriggerScriptId.error.tooLong"),
                    });
                }
            }
            {
                switch (EnableCollaborateSeasonRating) {
                    case "enable":
                    case "disable":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("namespace", "matchmaking.namespace.enableCollaborateSeasonRating.error.invalid"),
                        });
                }
            }
            if (EnableCollaborateSeasonRating == "enable") {
                if (CollaborateSeasonRatingNamespaceId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.collaborateSeasonRatingNamespaceId.error.tooLong"),
                    });
                }
            }
            if (EnableCollaborateSeasonRating == "enable") {
                if (CollaborateSeasonRatingTtl < 60) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.collaborateSeasonRatingTtl.error.invalid"),
                    });
                }
                if (CollaborateSeasonRatingTtl > 7200) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.collaborateSeasonRatingTtl.error.invalid"),
                    });
                }
            }
            {
                switch (EnableCollaborateChat) {
                    case "enable":
                    case "disable":
                        break;
                    default:
                        throw new Gs2.Core.Exception.BadRequestException(new [] {
                            new RequestError("namespace", "matchmaking.namespace.enableCollaborateChat.error.invalid"),
                        });
                }
            }
            if (EnableCollaborateChat == "enable") {
                if (CollaborateChatNamespaceId.Length > 1024) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.collaborateChatNamespaceId.error.tooLong"),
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
                if (CreatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.createdAt.error.invalid"),
                    });
                }
                if (CreatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.createdAt.error.invalid"),
                    });
                }
            }
            {
                if (UpdatedAt < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.updatedAt.error.invalid"),
                    });
                }
                if (UpdatedAt > 32503680000000) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.updatedAt.error.invalid"),
                    });
                }
            }
            {
                if (Revision < 0) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.revision.error.invalid"),
                    });
                }
                if (Revision > 9223372036854775805) {
                    throw new Gs2.Core.Exception.BadRequestException(new [] {
                        new RequestError("namespace", "matchmaking.namespace.revision.error.invalid"),
                    });
                }
            }
        }

        public object Clone() {
            return new Namespace {
                NamespaceId = NamespaceId,
                Name = Name,
                Description = Description,
                TransactionSetting = TransactionSetting?.Clone() as Gs2.Gs2Matchmaking.Model.TransactionSetting,
                TransactionSettingV2 = TransactionSettingV2?.Clone() as Gs2.Gs2Matchmaking.Model.TransactionSettingV2,
                EnableRating = EnableRating,
                EnableDisconnectDetection = EnableDisconnectDetection,
                DisconnectDetectionTimeoutSeconds = DisconnectDetectionTimeoutSeconds,
                CreateGatheringTriggerType = CreateGatheringTriggerType,
                CreateGatheringTriggerRealtimeNamespaceId = CreateGatheringTriggerRealtimeNamespaceId,
                CreateGatheringTriggerScriptId = CreateGatheringTriggerScriptId,
                CompleteMatchmakingTriggerType = CompleteMatchmakingTriggerType,
                CompleteMatchmakingTriggerRealtimeNamespaceId = CompleteMatchmakingTriggerRealtimeNamespaceId,
                CompleteMatchmakingTriggerScriptId = CompleteMatchmakingTriggerScriptId,
                EnableCollaborateSeasonRating = EnableCollaborateSeasonRating,
                CollaborateSeasonRatingNamespaceId = CollaborateSeasonRatingNamespaceId,
                CollaborateSeasonRatingTtl = CollaborateSeasonRatingTtl,
                EnableCollaborateChat = EnableCollaborateChat,
                CollaborateChatNamespaceId = CollaborateChatNamespaceId,
                ChangeRatingScript = ChangeRatingScript?.Clone() as Gs2.Gs2Matchmaking.Model.ScriptSetting,
                JoinNotification = JoinNotification?.Clone() as Gs2.Gs2Matchmaking.Model.NotificationSetting,
                LeaveNotification = LeaveNotification?.Clone() as Gs2.Gs2Matchmaking.Model.NotificationSetting,
                CompleteNotification = CompleteNotification?.Clone() as Gs2.Gs2Matchmaking.Model.NotificationSetting,
                ChangeRatingNotification = ChangeRatingNotification?.Clone() as Gs2.Gs2Matchmaking.Model.NotificationSetting,
                LogSetting = LogSetting?.Clone() as Gs2.Gs2Matchmaking.Model.LogSetting,
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt,
                Revision = Revision,
            };
        }
    }
}