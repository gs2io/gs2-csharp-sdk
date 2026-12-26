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
 *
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
using Gs2.Gs2Distributor.Domain.Iterator;
using Gs2.Gs2Distributor.Model.Cache;
using Gs2.Gs2Distributor.Domain.Model;
using Gs2.Gs2Distributor.Request;
using Gs2.Gs2Distributor.Result;
using Gs2.Gs2Auth.Model;
using Gs2.Util.LitJson;
using Gs2.Core;
using Gs2.Core.Domain;
using Gs2.Core.Exception;
using Gs2.Gs2Distributor.Model;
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

namespace Gs2.Gs2Distributor.Domain
{

    public class Gs2Distributor {

        private readonly List<AutoRunStampSheetNotification> _completedStampSheets = new List<AutoRunStampSheetNotification>();
        private readonly List<AutoRunTransactionNotification> _completedTransactions = new List<AutoRunTransactionNotification>();
        private readonly Gs2.Core.Domain.Gs2 _gs2;
        private readonly Gs2DistributorRestClient _client;

        public Gs2Distributor(
            Gs2.Core.Domain.Gs2 gs2
        ) {
            this._gs2 = gs2;
            this._client = new Gs2DistributorRestClient(
                gs2.RestSession
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Gs2Distributor.Domain.Model.NamespaceDomain> CreateNamespaceFuture(
            CreateNamespaceRequest request
        ) => CreateNamespaceAsync(request).ToGs2Future();
        #endif

        #if GS2_ENABLE_UNITASK
        public async UniTask<Gs2.Gs2Distributor.Domain.Model.NamespaceDomain> CreateNamespaceAsync(
        #else
        public async Task<Gs2.Gs2Distributor.Domain.Model.NamespaceDomain> CreateNamespaceAsync(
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
            var domain = new Gs2.Gs2Distributor.Domain.Model.NamespaceDomain(
                this._gs2,
                result?.Item?.Name
            );
            return domain;
        }
        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Gs2Distributor.Model.Namespace> Namespaces(
        )
        {
            return new DescribeNamespacesIterator(
                this._gs2,
                this._client
            );
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Gs2Distributor.Model.Namespace> NamespacesAsync(
            #else
        public DescribeNamespacesIterator NamespacesAsync(
            #endif
        )
        {
            return new DescribeNamespacesIterator(
                this._gs2,
                this._client
            );
        }
        #endif

        public ulong SubscribeNamespaces(
            Action<Gs2.Gs2Distributor.Model.Namespace[]> callback
        )
        {
            return this._gs2.Cache.ListSubscribe<Gs2.Gs2Distributor.Model.Namespace>(
                (null as Gs2.Gs2Distributor.Model.Namespace).CacheParentKey(
                    null
                ),
                callback,
                () =>
                {
        #if UNITY_2017_1_OR_NEWER && GS2_ENABLE_UNITASK
                    async UniTask Impl() {
                        try {
                            await UniTask.SwitchToMainThread();
                            callback.Invoke(await NamespacesAsync().ToArrayAsync());
                        }
                        catch (System.Exception) {
                            // ignored
                        }
                    }
                    Impl().Forget();
        #endif
                }
            );
        }

        #if UNITY_2017_1_OR_NEWER && GS2_ENABLE_UNITASK
        public async UniTask<ulong> SubscribeNamespacesWithInitialCallAsync(
            Action<Gs2.Gs2Distributor.Model.Namespace[]> callback
        )
        {
            var items = await NamespacesAsync(
            ).ToArrayAsync();
            var callbackId = SubscribeNamespaces(
                callback
            );
            callback.Invoke(items);
            return callbackId;
        }
        #endif

        public void UnsubscribeNamespaces(
            ulong callbackId
        )
        {
            this._gs2.Cache.ListUnsubscribe<Gs2.Gs2Distributor.Model.Namespace>(
                (null as Gs2.Gs2Distributor.Model.Namespace).CacheParentKey(
                    null
                ),
                callbackId
            );
        }

        public void InvalidateNamespaces(
        )
        {
            this._gs2.Cache.ClearListCache<Gs2.Gs2Distributor.Model.Namespace>(
                (null as Gs2.Gs2Distributor.Model.Namespace).CacheParentKey(
                    null
                )
            );
        }

        public Gs2.Gs2Distributor.Domain.Model.NamespaceDomain Namespace(
            string namespaceName
        ) {
            return new Gs2.Gs2Distributor.Domain.Model.NamespaceDomain(
                this._gs2,
                namespaceName
            );
        }

        public void UpdateCacheFromStampSheet(
                string transactionId,
                int? timeOffset,
                string method,
                string request,
                string result
        ) {
        }

        public void UpdateCacheFromStampTask(
                string taskId,
                int? timeOffset,
                string method,
                string request,
                string result
        ) {
        }

        public void UpdateCacheFromJobResult(
                string method,
                int? timeOffset,
                Gs2.Gs2JobQueue.Model.Job job,
                Gs2.Gs2JobQueue.Model.JobResultBody result
        ) {
        }
    #if UNITY_2017_1_OR_NEWER
        [Serializable]
        private class AutoRunStampSheetNotificationEvent : UnityEvent<AutoRunStampSheetNotification>
        {

        }

        [SerializeField]
        private AutoRunStampSheetNotificationEvent onAutoRunStampSheetNotification = new AutoRunStampSheetNotificationEvent();

        public event UnityAction<AutoRunStampSheetNotification> OnAutoRunStampSheetNotification
        {
            add => onAutoRunStampSheetNotification.AddListener(value);
            remove => onAutoRunStampSheetNotification.RemoveListener(value);
        }
    #endif
    #if UNITY_2017_1_OR_NEWER
        [Serializable]
        private class AutoRunTransactionNotificationEvent : UnityEvent<AutoRunTransactionNotification>
        {

        }

        [SerializeField]
        private AutoRunTransactionNotificationEvent onAutoRunTransactionNotification = new AutoRunTransactionNotificationEvent();

        public event UnityAction<AutoRunTransactionNotification> OnAutoRunTransactionNotification
        {
            add => onAutoRunTransactionNotification.AddListener(value);
            remove => onAutoRunTransactionNotification.RemoveListener(value);
        }
    #endif

        public void HandleNotification(
                CacheDatabase cache,
                string action,
                string payload
        ) {
            switch (action) {
                case "AutoRunStampSheetNotification": {
                    lock (_completedStampSheets)
                    {
                        var notification = NotificationPayload.Parse(payload, AutoRunStampSheetNotification.FromJson, AutoRunStampSheetNotification.IntegerFields);
                        Telemetry.EndTransaction(notification.TransactionId);
                        _gs2.Cache.Delete<Gs2.Gs2Distributor.Model.StampSheetResult>(
                            (null as Gs2.Gs2Distributor.Model.StampSheetResult).CacheParentKey(
                                notification.NamespaceName,
                                notification.UserId,
                                null
                            ),
                            (null as Gs2.Gs2Distributor.Model.StampSheetResult).CacheKey(
                                notification.TransactionId
                            )
                        );
                        _completedStampSheets.Add(notification);
                        _gs2.CompletionSignals.Notify(CompletionSignals.TransactionKey(notification.TransactionId)); /* diff +++ */
    #if UNITY_2017_1_OR_NEWER
                        onAutoRunStampSheetNotification.Invoke(notification);
    #endif
                    }
                    break;
                }
                case "AutoRunTransactionNotification": {
                    lock (_completedTransactions)
                    {
                        var notification = NotificationPayload.Parse(payload, AutoRunTransactionNotification.FromJson, AutoRunTransactionNotification.IntegerFields);
                        _gs2.Cache.Delete<Gs2.Gs2Distributor.Model.TransactionResult>(
                            (null as Gs2.Gs2Distributor.Model.TransactionResult).CacheParentKey(
                                notification.NamespaceName,
                                notification.UserId,
                                null
                            ),
                            (null as Gs2.Gs2Distributor.Model.TransactionResult).CacheKey(
                                notification.TransactionId
                            )
                        );
                        _completedTransactions.Add(notification);
                        _gs2.CompletionSignals.Notify(CompletionSignals.TransactionKey(notification.TransactionId)); /* diff +++ */
    #if UNITY_2017_1_OR_NEWER
                        onAutoRunTransactionNotification.Invoke(notification);
    #endif
                    }
                    break;
                }
            }
        }
        

/* diff +++ start */
    #if UNITY_2017_1_OR_NEWER
        public Gs2Future<int> LoadUserDataFuture(
            AccessToken accessToken
        ) => LoadUserDataAsync(accessToken).ToGs2Future();
    #endif

    #if GS2_ENABLE_UNITASK
        public async UniTask<int> LoadUserDataAsync(
    #else
        public async Task<int> LoadUserDataAsync(
    #endif
            AccessToken accessToken
        )
        {
            if (accessToken == null) {
                throw new ArgumentNullException(nameof(accessToken));
            }
            var loaded = 0;
            var hasUnreadableEntry = false;
            var listCached = new HashSet<(string service, string kind, string parentKey)>();
            string pageToken = null;
            while (true) {
                var result = await _client.DescribeUserDataAsync(
                    new DescribeUserDataRequest()
                        .WithContextStack(_gs2.DefaultContextStack)
                        .WithAccessToken(accessToken.Token)
                        .WithPageToken(pageToken)
                        .WithLimit(100)
                );
                foreach (var entry in result.Items ?? Array.Empty<UserDataEntry>()) {
                    string parentKey;
                    try {
                        parentKey = _gs2.PutUserData(entry.Service, entry.NamespaceName, accessToken.UserId, accessToken.TimeOffset, entry.Kind, entry.Payload);
                    }
                    catch (System.Exception) {
                        hasUnreadableEntry = true;
                        continue;
                    }
                    if (parentKey == null) {
                        continue;
                    }
                    loaded++;
                    listCached.Add((entry.Service, entry.Kind, parentKey));
                }
                pageToken = result.NextPageToken;
                if (string.IsNullOrEmpty(pageToken)) {
                    break;
                }
            }
            foreach (var (service, kind, parentKey) in listCached) {
                _gs2.SetListCached(service, accessToken.TimeOffset, kind, parentKey);
            }
            if (!hasUnreadableEntry) {
                _gs2.SetUserDataLoaded(accessToken.UserId, accessToken.TimeOffset);
            }
            return loaded;
        }

    #if UNITY_2017_1_OR_NEWER
        public Gs2Future<int> LoadMasterDataFuture(
            MasterDataTarget[] targets
        ) => LoadMasterDataAsync(targets).ToGs2Future();
    #endif

        /// <summary>
        /// 指定したネームスペースのマスターデータをまとめて読み、キャッシュへ入れる。戻り値はキャッシュへ入れた件数。
        /// 入れたモデルは期限で消えない。マスターデータを更新したときは、もう一度呼ぶと丸ごと入れ替わる。
        /// </summary>
    #if GS2_ENABLE_UNITASK
        public async UniTask<int> LoadMasterDataAsync(
    #else
        public async Task<int> LoadMasterDataAsync(
    #endif
            MasterDataTarget[] targets
        )
        {
            if (targets == null) {
                throw new ArgumentNullException(nameof(targets));
            }
            if (targets.Length == 0) {
                return 0;
            }
            var entries = new List<MasterDataEntry>();
            string pageToken = null;
            while (true) {
                var result = await _client.DescribeMasterDataAsync(
                    new DescribeMasterDataRequest()
                        .WithContextStack(_gs2.DefaultContextStack)
                        .WithTargets(targets)
                        .WithPageToken(pageToken)
                );
                entries.AddRange(result.Items ?? Array.Empty<MasterDataEntry>());
                pageToken = result.NextPageToken;
                if (string.IsNullOrEmpty(pageToken)) {
                    break;
                }
            }
            // 途中のページで失敗したら前のキャッシュを残すように、全部届いてから入れ替える
            var loaded = 0;
            var callbacks = new List<Action>();
            foreach (var target in targets.Select(v => (v.Service, v.NamespaceName)).Distinct()) {
                loaded += _gs2.ReplaceMasterData(
                    target.Service,
                    target.NamespaceName,
                    entries.Where(v => v.Service == target.Service && v.NamespaceName == target.NamespaceName)
                        .Select(v => (v.Kind, v.Payload)).ToArray(),
                    callbacks
                );
            }
            CacheDatabase.InvokeCallbacks(callbacks);
            return loaded;
        }

/* diff +++ end */
    #if UNITY_2017_1_OR_NEWER
        public Gs2Future DispatchFuture(
            AccessToken accessToken
        ) => DispatchAsync(accessToken).ToGs2Future();
    #endif

    #if GS2_ENABLE_UNITASK
        public async UniTask DispatchAsync(
    #else
        public async Task DispatchAsync(
    #endif
            AccessToken accessToken
        )
        {
            AutoRunStampSheetNotification[] copiedCompletedStampSheets = null;

            lock (_completedStampSheets)
            {
                if (_completedStampSheets.Count > 0) {
                    copiedCompletedStampSheets = new AutoRunStampSheetNotification[_completedStampSheets.Count];
                    _completedStampSheets.Where(v => v.UserId == accessToken.UserId).ToList()
                        .CopyTo(copiedCompletedStampSheets);
                    foreach (var copiedCompletedStampSheet in copiedCompletedStampSheets) {
                        _completedStampSheets.Remove(copiedCompletedStampSheet);
                    }
                }
            }

            Gs2.Gs2Distributor.Domain.Model.StampSheetResultAccessTokenDomain StampSheetResultOf(AutoRunStampSheetNotification notification) => _gs2.Distributor.Namespace(
                    notification.NamespaceName
                ).AccessToken(
                    accessToken
                ).StampSheetResult(
                    notification.TransactionId
                );

            var completedStampSheets = copiedCompletedStampSheets?.Where(v => v != null).ToArray() ?? Array.Empty<AutoRunStampSheetNotification>();
            foreach (var completedStampSheet in completedStampSheets) {
                StampSheetResultOf(completedStampSheet).Invalidate();
            }
            await CompletedResults.PrefetchAsync(completedStampSheets, v => StampSheetResultOf(v).ModelAsync());

            foreach (var completedStampSheet in completedStampSheets) {
                var autoRun = new AutoStampSheetAccessTokenDomain(
                    _gs2,
                    accessToken,
                    completedStampSheet.TransactionId,
                    completedStampSheet.NamespaceName
                );
                try
                {
                    await autoRun.WaitAsync();
                }
                catch (NotFoundException)
                {
                }
            }

            AutoRunTransactionNotification[] copiedCompletedTransactions = null;

            lock (_completedTransactions)
            {
                if (_completedTransactions.Count > 0) {
                    copiedCompletedTransactions = new AutoRunTransactionNotification[_completedTransactions.Count];
                    _completedTransactions.Where(v => v.UserId == accessToken.UserId).ToList().CopyTo(copiedCompletedTransactions);
                    foreach (var copiedCompletedTransaction in copiedCompletedTransactions) {
                        _completedTransactions.Remove(copiedCompletedTransaction);
                    }
                }
            }

            Gs2.Gs2Distributor.Domain.Model.TransactionResultAccessTokenDomain TransactionResultOf(AutoRunTransactionNotification notification) => _gs2.Distributor.Namespace(
                    notification.NamespaceName
                ).AccessToken(
                    accessToken
                ).TransactionResult(
                    notification.TransactionId
                );

            var completedTransactions = copiedCompletedTransactions?.Where(v => v != null).ToArray() ?? Array.Empty<AutoRunTransactionNotification>();
            foreach (var completedTransaction in completedTransactions) {
                TransactionResultOf(completedTransaction).Invalidate();
            }
            await CompletedResults.PrefetchAsync(completedTransactions, v => TransactionResultOf(v).ModelAsync());

            foreach (var completedTransaction in completedTransactions) {
                var autoRun = new AutoTransactionAccessTokenDomain(
                    _gs2,
                    accessToken,
                    completedTransaction.TransactionId,
                    completedTransaction.NamespaceName
                );
                try
                {
                    await autoRun.WaitAsync();
                }
                catch (NotFoundException)
                {
                }
            }
        }

    #if UNITY_2017_1_OR_NEWER
        public Gs2Future DispatchByUserIdFuture(
            string userId
        ) => DispatchByUserIdAsync(userId).ToGs2Future();
    #endif

    #if GS2_ENABLE_UNITASK
        public async UniTask DispatchByUserIdAsync(
    #else
        public async Task DispatchByUserIdAsync(
    #endif
            string userId
        )
        {
            AutoRunStampSheetNotification[] copiedCompletedStampSheets = null;

            lock (_completedStampSheets)
            {
                if (_completedStampSheets.Count > 0) {
                    copiedCompletedStampSheets = new AutoRunStampSheetNotification[_completedStampSheets.Count];
                    _completedStampSheets.Where(v => v.UserId == userId).ToList().CopyTo(copiedCompletedStampSheets);
                    foreach (var copiedCompletedStampSheet in copiedCompletedStampSheets) {
                        _completedStampSheets.Remove(copiedCompletedStampSheet);
                    }
                }
            }

            Gs2.Gs2Distributor.Domain.Model.StampSheetResultDomain StampSheetResultOf(AutoRunStampSheetNotification notification) => _gs2.Distributor.Namespace(
                    notification.NamespaceName
                ).User(
                    userId
                ).StampSheetResult(
                    notification.TransactionId
                );

            var completedStampSheets = copiedCompletedStampSheets?.Where(v => v != null).ToArray() ?? Array.Empty<AutoRunStampSheetNotification>();
            foreach (var completedStampSheet in completedStampSheets) {
                StampSheetResultOf(completedStampSheet).Invalidate();
            }
            await CompletedResults.PrefetchAsync(completedStampSheets, v => StampSheetResultOf(v).ModelAsync());

            foreach (var completedStampSheet in completedStampSheets) {
                var autoRun = new AutoStampSheetDomain(
                    _gs2,
                    userId,
                    completedStampSheet.TransactionId,
                    completedStampSheet.NamespaceName
                );
                try
                {
                    await autoRun.WaitAsync();
                }
                catch (NotFoundException)
                {
                }
            }

            AutoRunTransactionNotification[] copiedCompletedTransactions = null;

            lock (_completedTransactions)
            {
                if (_completedTransactions.Count > 0) {
                    copiedCompletedTransactions = new AutoRunTransactionNotification[_completedTransactions.Count];
                    _completedTransactions.Where(v => v.UserId == userId).ToList().CopyTo(copiedCompletedTransactions);
                    foreach (var copiedCompletedTransaction in copiedCompletedTransactions) {
                        _completedTransactions.Remove(copiedCompletedTransaction);
                    }
                }
            }

            Gs2.Gs2Distributor.Domain.Model.TransactionResultDomain TransactionResultOf(AutoRunTransactionNotification notification) => _gs2.Distributor.Namespace(
                    notification.NamespaceName
                ).User(
                    userId
                ).TransactionResult(
                    notification.TransactionId
                );

            var completedTransactions = copiedCompletedTransactions?.Where(v => v != null).ToArray() ?? Array.Empty<AutoRunTransactionNotification>();
            foreach (var completedTransaction in completedTransactions) {
                TransactionResultOf(completedTransaction).Invalidate();
            }
            await CompletedResults.PrefetchAsync(completedTransactions, v => TransactionResultOf(v).ModelAsync());

            foreach (var completedTransaction in completedTransactions) {
                var autoRun = new AutoTransactionDomain(
                    _gs2,
                    userId,
                    completedTransaction.TransactionId,
                    completedTransaction.NamespaceName
                );
                try
                {
                    await autoRun.WaitAsync();
                }
                catch (NotFoundException)
                {
                }
            }
        }
    }
}
