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
	/// A request stopped by a GS2-Version maintenance (HTTP 426 with the reason "maintenance").
	/// It is an UpgradeRequiredException, so code that handles that keeps working: go back to the title and run
	/// the version check again, whose result carries the running maintenances (for example the message to show).
	/// Retrying does not help.
	/// </summary>
	public class MaintenanceException : UpgradeRequiredException
	{
		// ReSharper disable once InconsistentNaming
		public MaintenanceException(string message) : base(message)
		{
		}

		// ReSharper disable once InconsistentNaming
		public MaintenanceException(RequestError[] errors) : base(errors)
		{
		}

		/// <summary>
		/// Whether the 426 errors are a GS2-Version maintenance (their detail is "version.maintenance.&lt;name&gt;.error.maintenance").
		/// </summary>
		public static bool IsMaintenance(RequestError[] errors)
		{
			if (errors == null) {
				return false;
			}
			foreach (var error in errors) {
				if (error?.message != null && error.message.StartsWith("version.maintenance.")) {
					return true;
				}
			}
			return false;
		}
	}
}
