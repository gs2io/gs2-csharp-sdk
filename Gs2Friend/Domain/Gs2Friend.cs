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
 * deny overwrite
 */
// ReSharper disable RedundantNameQualifier
// ReSharper disable RedundantUsingDirective
// ReSharper disable CheckNamespace
// ReSharper disable PartialTypeWithSinglePart
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedAutoPropertyAccessor.Global
// ReSharper disable UseObjectOrCollectionInitializer
// ReSharper disable ArrangeThisQualifier
// ReSharper disable NotAccessedField.Local

#pragma warning disable 1998
#pragma warning disable CS0414 // Field is assigned but its value is never used

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Gs2.Core.Model;
using Gs2.Core.Net;
using Gs2.Core.Util;
using Gs2.Gs2Friend.Domain.Iterator;
using Gs2.Gs2Friend.Model.Cache;
using Gs2.Gs2Friend.Domain.Model;
using Gs2.Gs2Friend.Request;
using Gs2.Gs2Friend.Result;
using Gs2.Gs2Auth.Model;
using Gs2.Util.LitJson;
using Gs2.Core;
using Gs2.Core.Domain;
using Gs2.Core.Exception;
using Gs2.Gs2Friend.Model;
#if UNITY_2017_1_OR_NEWER
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Scripting;
#endif
#if GS2_ENABLE_UNITASK
using Cysharp.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Linq;
#else
using System.Threading;
using System.Threading.Tasks;
#endif

namespace Gs2.Gs2Friend.Domain
{

    public class Gs2Friend {
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2FriendRestClient _client;
        public string Url { get; set; } = null!;
        public string UploadToken { get; set; } = null!;
        public string UploadUrl { get; set; } = null!;

        public Gs2Friend(
            Gs2.Core.Domain.Gs2 gs2
        ) {
            this._gs2 = gs2;
            this._client = new Gs2FriendRestClient(
                gs2.RestSession
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Friend.Domain.Model.NamespaceDomain> CreateNamespaceFuture(
            CreateNamespaceRequest request
        ) => CreateNamespaceAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Friend.Domain.Model.NamespaceDomain> CreateNamespaceAsync(
        #else
        public async Task<Gs2.Gs2Friend.Domain.Model.NamespaceDomain> CreateNamespaceAsync(
        #endif
            CreateNamespaceRequest request
        ) {
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.CreateNamespaceAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = new Gs2.Gs2Friend.Domain.Model.NamespaceDomain(
                this._gs2,
                result?.Item?.Name
            );
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2Friend> DumpUserDataFuture(
            DumpUserDataByUserIdRequest request
        ) => DumpUserDataAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2Friend> DumpUserDataAsync(
        #else
        public async Task<Gs2Friend> DumpUserDataAsync(
        #endif
            DumpUserDataByUserIdRequest request
        ) {
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.DumpUserDataByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2Friend> CheckDumpUserDataFuture(
            CheckDumpUserDataByUserIdRequest request
        ) => CheckDumpUserDataAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2Friend> CheckDumpUserDataAsync(
        #else
        public async Task<Gs2Friend> CheckDumpUserDataAsync(
        #endif
            CheckDumpUserDataByUserIdRequest request
        ) {
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.CheckDumpUserDataByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;
            this.Url = domain.Url = result?.Url;
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2Friend> CleanUserDataFuture(
            CleanUserDataByUserIdRequest request
        ) => CleanUserDataAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2Friend> CleanUserDataAsync(
        #else
        public async Task<Gs2Friend> CleanUserDataAsync(
        #endif
            CleanUserDataByUserIdRequest request
        ) {
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.CleanUserDataByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2Friend> CheckCleanUserDataFuture(
            CheckCleanUserDataByUserIdRequest request
        ) => CheckCleanUserDataAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2Friend> CheckCleanUserDataAsync(
        #else
        public async Task<Gs2Friend> CheckCleanUserDataAsync(
        #endif
            CheckCleanUserDataByUserIdRequest request
        ) {
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.CheckCleanUserDataByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2Friend> PrepareImportUserDataFuture(
            PrepareImportUserDataByUserIdRequest request
        ) => PrepareImportUserDataAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2Friend> PrepareImportUserDataAsync(
        #else
        public async Task<Gs2Friend> PrepareImportUserDataAsync(
        #endif
            PrepareImportUserDataByUserIdRequest request
        ) {
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.PrepareImportUserDataByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;
            this.UploadToken = domain.UploadToken = result?.UploadToken;
            this.UploadUrl = domain.UploadUrl = result?.UploadUrl;
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2Friend> ImportUserDataFuture(
            ImportUserDataByUserIdRequest request
        ) => ImportUserDataAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2Friend> ImportUserDataAsync(
        #else
        public async Task<Gs2Friend> ImportUserDataAsync(
        #endif
            ImportUserDataByUserIdRequest request
        ) {
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.ImportUserDataByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;
            return domain;
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2Friend> CheckImportUserDataFuture(
            CheckImportUserDataByUserIdRequest request
        ) => CheckImportUserDataAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2Friend> CheckImportUserDataAsync(
        #else
        public async Task<Gs2Friend> CheckImportUserDataAsync(
        #endif
            CheckImportUserDataByUserIdRequest request
        ) {
            var result = await request.InvokeAsync(
                _gs2.Cache,
                null,
                null,
                () => this._client.CheckImportUserDataByUserIdAsync(request)
            );
            _gs2.UpdateCacheFromScriptTransactionResults(
                result?.Metadata,
                null
            );
            var domain = this;
            this.Url = domain.Url = result?.Url;
            return domain;
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Friend.Model.Namespace> Namespaces(
/* diff --- start
            string namePrefix = null
 diff --- end */
        )
        {
            return new DescribeNamespacesIterator(
                this._gs2,
/* diff --- start
                this._client,
                namePrefix
 diff --- end */
                this._client /* diff +++ */
            );
        }
        #endif

/* diff --- start
        //#if GS2_ENABLE_UNITASK
 diff --- end */
/* diff +++ start */
        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if GS2_ENABLE_UNITASK
/* diff +++ end */
        public IUniTaskAsyncEnumerable<Gs2.Gs2Friend.Model.Namespace> NamespacesAsync(
        #else
        public DescribeNamespacesIterator NamespacesAsync(
/* diff --- start
        //#endif
            string namePrefix = null
 diff --- end */
            #endif // diff +++
        )
        {
            return new DescribeNamespacesIterator(
                this._gs2,
/* diff --- start
                this._client,
                namePrefix
 diff --- end */
                this._client /* diff +++ */
            );
        }
        #endif // diff +++

        public Gs2.Gs2Friend.Domain.Model.NamespaceDomain Namespace(
            string namespaceName
        ) {
            return new Gs2.Gs2Friend.Domain.Model.NamespaceDomain(
                this._gs2,
                namespaceName
            );
        }

    #if UNITY_2017_1_OR_NEWER
        public static UnityEvent<string, UpdateProfileByUserIdRequest, UpdateProfileByUserIdResult> UpdateProfileByUserIdComplete = new UnityEvent<string, UpdateProfileByUserIdRequest, UpdateProfileByUserIdResult>();
    #else
        public static Action<string, UpdateProfileByUserIdRequest, UpdateProfileByUserIdResult> UpdateProfileByUserIdComplete;
    #endif

        public void UpdateCacheFromStampSheet(
                string transactionId,
                int? timeOffset,
                string method,
                string request,
                string result
        ) {
                switch (method) {
                    case "UpdateProfileByUserId": {
                        var requestModel = UpdateProfileByUserIdRequest.FromJson(JsonMapper.ToObject(request));
                        var resultModel = UpdateProfileByUserIdResult.FromJson(JsonMapper.ToObject(result));

                        resultModel.PutCache(
                            _gs2.Cache,
                            requestModel.UserId,
                            timeOffset,
                            requestModel
                        );

                        UpdateProfileByUserIdComplete?.Invoke(
                            transactionId,
                            requestModel,
                            resultModel
                        );
                        break;
                    }
                }
        }

        public void UpdateCacheFromStampTask(
                string taskId,
                int? timeOffset,
                string method,
                string request,
                string result
        ) {
                switch (method) {
                    case "VerifyFollowByUserId": {
                        if (result == null) {
                            break;
                        }
                        var requestModel = VerifyFollowByUserIdRequest.FromJson(JsonMapper.ToObject(request));
                        var resultModel = VerifyFollowByUserIdResult.FromJson(JsonMapper.ToObject(result));
                        resultModel.PutCache(
                            _gs2.Cache,
                            requestModel.UserId,
                            timeOffset,
                            requestModel
                        );
                        break;
                    }
                    case "VerifyFriendByUserId": {
                        if (result == null) {
                            break;
                        }
                        var requestModel = VerifyFriendByUserIdRequest.FromJson(JsonMapper.ToObject(request));
                        var resultModel = VerifyFriendByUserIdResult.FromJson(JsonMapper.ToObject(result));
                        resultModel.PutCache(
                            _gs2.Cache,
                            requestModel.UserId,
                            timeOffset,
                            requestModel
                        );
                        break;
                    }
                    case "VerifyFriendCountByUserId": {
                        if (result == null) {
                            break;
                        }
                        var requestModel = VerifyFriendCountByUserIdRequest.FromJson(JsonMapper.ToObject(request));
                        var resultModel = VerifyFriendCountByUserIdResult.FromJson(JsonMapper.ToObject(result));
                        resultModel.PutCache(
                            _gs2.Cache,
                            requestModel.UserId,
                            timeOffset,
                            requestModel
                        );
                        break;
                    }
                }
        }

        public void UpdateCacheFromJobResult(
                string method,
                int? timeOffset,
                Gs2.Gs2JobQueue.Model.Job job,
                Gs2.Gs2JobQueue.Model.JobResultBody result
        ) {
            switch (method) {
                case "update_profile_by_user_id": {
                    var requestModel = UpdateProfileByUserIdRequest.FromJson(JsonMapper.ToObject(job.Args));
                    var resultModel = UpdateProfileByUserIdResult.FromJson(JsonMapper.ToObject(result.Result));

                    resultModel.PutCache(
                        _gs2.Cache,
                        requestModel.UserId,
                        timeOffset,
                        requestModel
                    );

                    UpdateProfileByUserIdComplete?.Invoke(
                        job.JobId,
                        requestModel,
                        resultModel
                    );
                    break;
                }
            }
        }
    #if UNITY_2017_1_OR_NEWER
        [Serializable]
        private class FollowNotificationEvent : UnityEvent<FollowNotification>
        {

        }

        [SerializeField]
        private FollowNotificationEvent onFollowNotification = new FollowNotificationEvent();

        public event UnityAction<FollowNotification> OnFollowNotification
        {
            add => onFollowNotification.AddListener(value);
            remove => onFollowNotification.RemoveListener(value);
        }
    #endif
    #if UNITY_2017_1_OR_NEWER
        [Serializable]
        private class AcceptRequestNotificationEvent : UnityEvent<AcceptRequestNotification>
        {

        }

        [SerializeField]
        private AcceptRequestNotificationEvent onAcceptRequestNotification = new AcceptRequestNotificationEvent();

        public event UnityAction<AcceptRequestNotification> OnAcceptRequestNotification
        {
            add => onAcceptRequestNotification.AddListener(value);
            remove => onAcceptRequestNotification.RemoveListener(value);
        }
    #endif
    #if UNITY_2017_1_OR_NEWER
        [Serializable]
        private class RejectRequestNotificationEvent : UnityEvent<RejectRequestNotification>
        {

        }

        [SerializeField]
        private RejectRequestNotificationEvent onRejectRequestNotification = new RejectRequestNotificationEvent();

        public event UnityAction<RejectRequestNotification> OnRejectRequestNotification
        {
            add => onRejectRequestNotification.AddListener(value);
            remove => onRejectRequestNotification.RemoveListener(value);
        }
    #endif
    #if UNITY_2017_1_OR_NEWER
        [Serializable]
        private class DeleteFriendNotificationEvent : UnityEvent<DeleteFriendNotification>
        {

        }

        [SerializeField]
        private DeleteFriendNotificationEvent onDeleteFriendNotification = new DeleteFriendNotificationEvent();

        public event UnityAction<DeleteFriendNotification> OnDeleteFriendNotification
        {
            add => onDeleteFriendNotification.AddListener(value);
            remove => onDeleteFriendNotification.RemoveListener(value);
        }
    #endif
    #if UNITY_2017_1_OR_NEWER
        [Serializable]
        private class ReceiveRequestNotificationEvent : UnityEvent<ReceiveRequestNotification>
        {

        }

        [SerializeField]
        private ReceiveRequestNotificationEvent onReceiveRequestNotification = new ReceiveRequestNotificationEvent();

        public event UnityAction<ReceiveRequestNotification> OnReceiveRequestNotification
        {
            add => onReceiveRequestNotification.AddListener(value);
            remove => onReceiveRequestNotification.RemoveListener(value);
        }
    #endif
    #if UNITY_2017_1_OR_NEWER
        [Serializable]
        private class CancelRequestNotificationEvent : UnityEvent<CancelRequestNotification>
        {

        }

        [SerializeField]
        private CancelRequestNotificationEvent onCancelRequestNotification = new CancelRequestNotificationEvent();

        public event UnityAction<CancelRequestNotification> OnCancelRequestNotification
        {
            add => onCancelRequestNotification.AddListener(value);
            remove => onCancelRequestNotification.RemoveListener(value);
        }
    #endif

        public void HandleNotification(
                CacheDatabase cache,
                string action,
                string payload
        ) {
            switch (action) {
                case "FollowNotification": {
                    var notification = NotificationPayload.Parse(payload, FollowNotification.FromJson, FollowNotification.IntegerFields);
    #if UNITY_2017_1_OR_NEWER
                    onFollowNotification.Invoke(notification);
    #endif
                    break;
                }
                case "AcceptRequestNotification": {
                    var notification = NotificationPayload.Parse(payload, AcceptRequestNotification.FromJson, AcceptRequestNotification.IntegerFields);
/* diff --- start
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendRequest>(
                        (null as Gs2.Gs2Friend.Model.FriendRequest).CacheParentKey(
 diff --- end */
/* diff +++ start */
                    (null as Gs2.Gs2Friend.Model.SendFriendRequest).DeleteCacheForEachWithProfile(
                        _gs2.Cache,
                        notification.NamespaceName,
                        notification.UserId,
                        notification.TargetUserId,
                        null
                    );
                    (null as Gs2.Gs2Friend.Model.ReceiveFriendRequest).DeleteCacheForEachWithProfile(
                        _gs2.Cache,
                        notification.NamespaceName,
                        notification.TargetUserId,
                        notification.UserId,
                        null
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
/* diff +++ end */
                            notification.NamespaceName,
                            notification.UserId,
                            false, /* diff +++ */
                            null
                        )
                    );
/* diff --- start
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.Friend>(
                        (null as Gs2.Gs2Friend.Model.Friend).CacheParentKey(
 diff --- end */
/* diff +++ start */
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
/* diff +++ end */
                            notification.NamespaceName,
                            notification.UserId,
/* diff +++ start */
                            true,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.UserId,
                            null,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.TargetUserId,
                            false,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.TargetUserId,
                            true,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.TargetUserId,
                            null,
/* diff +++ end */
                            null
                        )
                    );
    #if UNITY_2017_1_OR_NEWER
                    onAcceptRequestNotification.Invoke(notification);
    #endif
                    break;
                }
                case "RejectRequestNotification": {
                    var notification = NotificationPayload.Parse(payload, RejectRequestNotification.FromJson, RejectRequestNotification.IntegerFields);
/* diff --- start
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendRequest>(
                        (null as Gs2.Gs2Friend.Model.FriendRequest).CacheParentKey(
 diff --- end */
/* diff +++ start */
                    (null as Gs2.Gs2Friend.Model.SendFriendRequest).DeleteCacheForEachWithProfile(
                        _gs2.Cache,
                        notification.NamespaceName,
                        notification.UserId,
                        notification.TargetUserId,
                        null
                    );
                    (null as Gs2.Gs2Friend.Model.ReceiveFriendRequest).DeleteCacheForEachWithProfile(
                        _gs2.Cache,
                        notification.NamespaceName,
                        notification.TargetUserId,
                        notification.UserId,
                        null
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
/* diff +++ end */
                            notification.NamespaceName,
                            notification.UserId,
                            false, /* diff +++ */
                            null
                        )
                    );
/* diff --- start
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.Friend>(
                        (null as Gs2.Gs2Friend.Model.Friend).CacheParentKey(
 diff --- end */
/* diff +++ start */
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
/* diff +++ end */
                            notification.NamespaceName,
                            notification.UserId,
/* diff +++ start */
                            true,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.UserId,
                            null,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.TargetUserId,
                            false,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.TargetUserId,
                            true,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.TargetUserId,
                            null,
/* diff +++ end */
                            null
                        )
                    );
    #if UNITY_2017_1_OR_NEWER
                    onRejectRequestNotification.Invoke(notification);
/* diff +++ start */
    #endif
                    break;
                }
                case "ReceiveRequestNotification": {
                    var notification = NotificationPayload.Parse(payload, ReceiveRequestNotification.FromJson, ReceiveRequestNotification.IntegerFields);
                    (null as Gs2.Gs2Friend.Model.SendFriendRequest).ClearListCacheForEachWithProfile(
                        _gs2.Cache,
                        notification.NamespaceName,
                        notification.FromUserId,
                        null
                    );
                    (null as Gs2.Gs2Friend.Model.ReceiveFriendRequest).ClearListCacheForEachWithProfile(
                        _gs2.Cache,
                        notification.NamespaceName,
                        notification.UserId,
                        null
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.UserId,
                            false,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.UserId,
                            true,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.UserId,
                            null,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.FromUserId,
                            false,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.FromUserId,
                            true,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                        (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                            notification.NamespaceName,
                            notification.FromUserId,
                            null,
                            null
                        )
                    );
    #if UNITY_2017_1_OR_NEWER
                    onReceiveRequestNotification.Invoke(notification);
/* diff +++ end */
    #endif
                    break;
                }
                case "DeleteFriendNotification": {
                    var notification = NotificationPayload.Parse(payload, DeleteFriendNotification.FromJson, DeleteFriendNotification.IntegerFields);
                    foreach (var withProfile in new bool?[] {false, true, null}) {
                        (null as Gs2.Gs2Friend.Model.FriendUser).DeleteCache(
                            _gs2.Cache,
                            notification.NamespaceName,
                            notification.UserId,
                            withProfile,
                            notification.FromUserId,
                            null
                        );
                        _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendUser>(
                            (null as Gs2.Gs2Friend.Model.FriendUser).CacheParentKey(
                                notification.NamespaceName,
                                notification.UserId,
                                withProfile,
                                null
                            )
                        );
                    }
    #if UNITY_2017_1_OR_NEWER
                    onDeleteFriendNotification.Invoke(notification);
    #endif
                    break;
                }
/* diff --- start
                case "ReceiveRequestNotification": {
                    var notification = NotificationPayload.Parse(payload, ReceiveRequestNotification.FromJson, ReceiveRequestNotification.IntegerFields);
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendRequest>(
                        (null as Gs2.Gs2Friend.Model.SendFriendRequest).CacheParentKey(
                            notification.NamespaceName,
                            notification.UserId,
                            null
                        )
                    );
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.FriendRequest>(
                        (null as Gs2.Gs2Friend.Model.ReceiveFriendRequest).CacheParentKey(
                            notification.NamespaceName,
                            notification.UserId,
                            null
                        )
                    );
    //#if UNITY_2017_1_OR_NEWER
                    onReceiveRequestNotification.Invoke(notification);
    //#endif
                    break;
                }
 diff --- end */
                case "CancelRequestNotification": {
                    var notification = NotificationPayload.Parse(payload, CancelRequestNotification.FromJson, CancelRequestNotification.IntegerFields);
/* diff --- start
                    (null as Gs2.Gs2Friend.Model.ReceiveFriendRequest).DeleteCache(
 diff --- end */
                    (null as Gs2.Gs2Friend.Model.ReceiveFriendRequest).DeleteCacheForEachWithProfile( /* diff +++ */
                        _gs2.Cache,
                        notification.NamespaceName,
                        notification.UserId,
                        notification.FromUserId,
                        null
                    );
/* diff --- start
                    _gs2.Cache.ClearListCache<Gs2.Gs2Friend.Model.ReceiveFriendRequest>(
                        (null as Gs2.Gs2Friend.Model.ReceiveFriendRequest).CacheParentKey(
                            notification.NamespaceName,
                            notification.UserId,
                            null
                        )
 diff --- end */
/* diff +++ start */
                    (null as Gs2.Gs2Friend.Model.ReceiveFriendRequest).ClearListCacheForEachWithProfile(
                        _gs2.Cache,
                        notification.NamespaceName,
                        notification.UserId,
                        null
/* diff +++ end */
                    );
    #if UNITY_2017_1_OR_NEWER
                    onCancelRequestNotification.Invoke(notification);
    #endif
                    break;
                }
            }
        }
    }
}
