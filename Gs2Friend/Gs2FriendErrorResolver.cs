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

namespace Gs2.Gs2Friend
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	public static class Gs2FriendErrorResolver
	{
		public static Gs2Exception Resolve(string method, Gs2Exception error)
		{
			if (error?.Errors == null) {
				return error;
			}
			Gs2Exception resolved = null;
			switch (method) {
				case "RegisterBlackList":
				case "RegisterBlackListByUserId":
					if (error.Errors.Any(v => v != null && v.code == "friend.blackList.targetUserId.duplicate")) {
						resolved = new Exception.AlreadyInBlackListException(error);
					}
					break;
				case "Follow":
				case "FollowByUserId":
					if (error.Errors.Any(v => v != null && v.code == "friend.followUser.targetUserId.duplicate")) {
						resolved = new Exception.AlreadyFollowingException(error);
					}
					else if (error.Errors.Any(v => v != null && v.code == "friend.blackList.targetUserId.blocked")) {
						resolved = new Exception.BlockedByBlackListException(error);
					}
					break;
				case "AddFriend":
				case "AddFriendByUserId":
					if (error.Errors.Any(v => v != null && v.code == "friend.friend.targetUserId.duplicate")) {
						resolved = new Exception.AlreadyFriendException(error);
					}
					break;
				case "SendRequest":
				case "SendRequestByUserId":
					if (error.Errors.Any(v => v != null && v.code == "friend.sendFriendRequest.targetUserId.self")) {
						resolved = new Exception.SendRequestToSelfException(error);
					}
					else if (error.Errors.Any(v => v != null && v.code == "friend.sendFriendRequest.capacity.full")) {
						resolved = new Exception.SendRequestCapacityFullException(error);
					}
					else if (error.Errors.Any(v => v != null && v.code == "friend.sendFriendRequest.targetUserId.duplicate")) {
						resolved = new Exception.DuplicateFriendRequestException(error);
					}
					else if (error.Errors.Any(v => v != null && v.code == "friend.blackList.targetUserId.blocked")) {
						resolved = new Exception.BlockedByBlackListException(error);
					}
					break;
				case "AcceptRequest":
				case "AcceptRequestByUserId":
					if (error.Errors.Any(v => v != null && v.code == "friend.friend.targetUserId.duplicate")) {
						resolved = new Exception.AlreadyFriendException(error);
					}
					else if (error.Errors.Any(v => v != null && v.code == "friend.blackList.targetUserId.blocked")) {
						resolved = new Exception.BlockedByBlackListException(error);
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