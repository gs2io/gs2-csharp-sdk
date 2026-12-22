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
using System.Linq;
using Gs2.Core.Exception;
#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace Gs2.Gs2SerialKey
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public static class Gs2SerialKeyErrorResolver
	{
		public static Gs2Exception Resolve(string method, Gs2Exception error)
		{
			if (error?.Errors == null) {
				return error;
			}
			Gs2Exception resolved = null;
			switch (method) {
				case "VerifyCode":
				case "VerifyCodeByUserId":
					if (error.Errors.Any(v => v != null && v.code == "code.failedAttempt.locked")) {
						resolved = new Exception.TooManyFailedAttemptsException(error);
					}
					break;
				case "Use":
				case "UseByUserId":
					if (error.Errors.Any(v => v != null && v.code == "code.status.invalid")) {
						resolved = new Exception.AlreadyUsedException(error);
					}
					else if (error.Errors.Any(v => v != null && v.code == "code.code.notFound")) {
						resolved = new Exception.CodeNotFoundException(error);
					}
					else if (error.Errors.Any(v => v != null && v.code == "code.failedAttempt.locked")) {
						resolved = new Exception.TooManyFailedAttemptsException(error);
					}
					break;
				case "AcquireCampaignRewardByUserId":
					if (error.Errors.Any(v => v != null && v.code == "code.code.notFound")) {
						resolved = new Exception.CodeNotFoundException(error);
					}
					else if (error.Errors.Any(v => v != null && v.code == "code.campaignCode.disabled")) {
						resolved = new Exception.CampaignCodeDisabledException(error);
					}
					else if (error.Errors.Any(v => v != null && v.code == "campaign.acquireActions.empty")) {
						resolved = new Exception.NoCampaignRewardException(error);
					}
					break;
				case "InvalidateSerialKey":
				case "ActivateSerialKey":
					if (error.Errors.Any(v => v != null && v.code == "code.status.invalid")) {
						resolved = new Exception.AlreadyUsedException(error);
					}
					else if (error.Errors.Any(v => v != null && v.code == "code.code.notFound")) {
						resolved = new Exception.CodeNotFoundException(error);
					}
					break;
			}
			if (resolved == null) {
				return error;
			}
			resolved.Metadata = error.Metadata;
			resolved.Result = error.Result;
			return resolved;
		}
	}
}