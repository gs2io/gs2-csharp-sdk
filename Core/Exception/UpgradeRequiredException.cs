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

using Gs2.Core.Model;

namespace Gs2.Core.Exception
{
	/// <summary>
	/// The client version is too old (HTTP 426), when the project enforces GS2-Version's version check on all APIs.
	/// The reason in the error details: "required" means the version check must be run again (no valid proof,
	/// for example after it expired); "outdated" means the app must be updated. Retrying does not help.
	/// </summary>
	public class UpgradeRequiredException : Gs2Exception
	{
		// ReSharper disable once InconsistentNaming
		public UpgradeRequiredException(string message) : base(message)
		{
		}

		// ReSharper disable once InconsistentNaming
		public UpgradeRequiredException(RequestError[] errors) : base(errors: errors)
		{
		}

		public override bool RecommendRetry => false;
		public override bool RecommendAutoRetry => false;
		public override int StatusCode => 426;
	}
}
