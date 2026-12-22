/**
 * Copyright 2016-2021 Game Server Services Inc. All rights reserved.
 *
 * These coded instructions, statements, and computer programs contain
 * proprietary information of Game Server Services Inc. and are protected by Federal copyright law.
 * They may not be disclosed to third parties or copied or duplicated in any form,
 * in whole or in part, without the prior written consent of Game Server Services Inc.
*/

using System;
using System.Collections.Generic;
using Gs2.Core.Control;
using Gs2.Core.Model;
using Gs2.Util.LitJson;
#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2SeasonRating.Model
{
	public class ChangeRatingNotification
	{
        internal static readonly string[] IntegerFields = { };
        public string NamespaceName { set; get; } = null!;
        public string SeasonName { set; get; } = null!;
        public string UserId { set; get; } = null!;
        public string ExperienceNamespaceName { set; get; } = null!;
        public string ExperienceName { set; get; } = null!;
        public string PropertyId { set; get; } = null!;
        public ChangeRatingNotification WithNamespaceName(string namespaceName) {
            this.NamespaceName = namespaceName;
            return this;
        }
        public ChangeRatingNotification WithSeasonName(string seasonName) {
            this.SeasonName = seasonName;
            return this;
        }
        public ChangeRatingNotification WithUserId(string userId) {
            this.UserId = userId;
            return this;
        }
        public ChangeRatingNotification WithExperienceNamespaceName(string experienceNamespaceName) {
            this.ExperienceNamespaceName = experienceNamespaceName;
            return this;
        }
        public ChangeRatingNotification WithExperienceName(string experienceName) {
            this.ExperienceName = experienceName;
            return this;
        }
        public ChangeRatingNotification WithPropertyId(string propertyId) {
            this.PropertyId = propertyId;
            return this;
        }

#if UNITY_2017_1_OR_NEWER
    	[Preserve]
#endif
        public static ChangeRatingNotification FromJson(JsonData data)
        {
            if (data == null) {
                return null;
            }
            return new ChangeRatingNotification()
                .WithNamespaceName(!data.Keys.Contains("namespaceName") || data["namespaceName"] == null ? null : (string)data["namespaceName"])
                .WithSeasonName(!data.Keys.Contains("seasonName") || data["seasonName"] == null ? null : (string)data["seasonName"])
                .WithUserId(!data.Keys.Contains("userId") || data["userId"] == null ? null : (string)data["userId"])
                .WithExperienceNamespaceName(!data.Keys.Contains("experienceNamespaceName") || data["experienceNamespaceName"] == null ? null : (string)data["experienceNamespaceName"])
                .WithExperienceName(!data.Keys.Contains("experienceName") || data["experienceName"] == null ? null : (string)data["experienceName"])
                .WithPropertyId(!data.Keys.Contains("propertyId") || data["propertyId"] == null ? null : (string)data["propertyId"]);
        }
    }
}
