using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Core.Util;
using Gs2.Core.Exception;
using Gs2.Core.Util;
#if UNITY_2017_1_OR_NEWER
using UnityEngine;
    #if GS2_ENABLE_UNITASK
using Cysharp.Threading.Tasks;
    #endif
#endif

namespace Gs2.Core.Domain
{
    public class CacheDatabase
    {
        private readonly object _syncRoot = new object();
        private readonly Dictionary<Type, Dictionary<string, Dictionary<string, Tuple<object, long>>>> _cache = new Dictionary<Type, Dictionary<string, Dictionary<string, Tuple<object, long>>>>();
        private readonly Dictionary<Type, Dictionary<string, Dictionary<string, Dictionary<ulong, Tuple<object, Action>>>>> _cacheUpdateCallback = new Dictionary<Type, Dictionary<string, Dictionary<string, Dictionary<ulong, Tuple<object, Action>>>>>();
        private readonly Dictionary<Type, HashSet<string>> _listCached = new Dictionary<Type, HashSet<string>>();
        private readonly Dictionary<Type, Dictionary<string, Dictionary<ulong, Tuple<object, Action>>>> _listCacheUpdateCallback = new Dictionary<Type, Dictionary<string, Dictionary<ulong, Tuple<object, Action>>>>();
        private readonly Dictionary<Type, HashSet<string>> _listCacheUpdateRequired = new Dictionary<Type, HashSet<string>>();
        private readonly Dictionary<Type, Dictionary<string, object>> _listCacheContexts = new Dictionary<Type, Dictionary<string, object>>();
        private readonly Dictionary<Type, Dictionary<string, long>> _listCachedUntil = new Dictionary<Type, Dictionary<string, long>>();
        private readonly Dictionary<Type, Dictionary<string, HashSet<string>>> _deletedFromListCache = new Dictionary<Type, Dictionary<string, HashSet<string>>>();
        private readonly Dictionary<Type, List<CachedListGroup>> _cachedListGroups = new Dictionary<Type, List<CachedListGroup>>();

        private sealed class CachedListGroup
        {
            internal Func<string, bool> Contains;
            internal long Until;
            internal readonly HashSet<string> ClearedParentKeys = new HashSet<string>();
        }

        private sealed class CacheLockEntry
        {
            internal readonly SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
            internal int ReferenceCount;
        }

        private readonly Dictionary<Type, Dictionary<string, Dictionary<string, CacheLockEntry>>> _lockObjects = new Dictionary<Type, Dictionary<string, Dictionary<string, CacheLockEntry>>>();
        internal int LockObjectCount
        {
            get
            {
                lock (_syncRoot)
                {
                    return _lockObjects.Values
                        .SelectMany(parents => parents.Values)
                        .Sum(entries => entries.Count);
                }
            }
        }

        public void Clear()
        {
            Action[] callbacks;
            lock (_syncRoot)
            {
                this._cache.Clear();
                this._listCached.Clear();
                this._listCacheContexts.Clear();
                this._listCacheUpdateRequired.Clear();
                this._listCachedUntil.Clear();
                this._deletedFromListCache.Clear();
                this._cachedListGroups.Clear();
                callbacks = this._cacheUpdateCallback.Values
                    .SelectMany(parentCallbacks => parentCallbacks.Values)
                    .SelectMany(itemCallbacks => itemCallbacks.Values)
                    .SelectMany(callbacksById => callbacksById.Values)
                    .Select(callback => callback.Item2)
                    .Concat(
                        this._listCacheUpdateCallback.Values
                            .SelectMany(parentCallbacks => parentCallbacks.Values)
                            .SelectMany(callbacksById => callbacksById.Values)
                            .Select(callback => callback.Item2)
                    )
                    .Where(callback => callback != null)
                    .ToArray();
            }
            InvokeCallbacks(callbacks);
        }

        public void ClearAndAllUnsubscribe()
        {
            lock (_syncRoot)
            {
                this._cache.Clear();
                this._listCached.Clear();
                this._listCacheContexts.Clear();
                this._listCacheUpdateRequired.Clear();
                this._listCachedUntil.Clear();
                this._deletedFromListCache.Clear();
                this._cachedListGroups.Clear();
                this._cacheUpdateCallback.Clear();
                this._listCacheUpdateCallback.Clear();
            }
        }

        public void SetListCached<TKind>(string parentKey, object listCacheContext = null)
        {
            Action<TKind[]>[] callbacks;
            TKind[] list;
            Action[] refetchCallbacks;
            lock (_syncRoot)
            {
                if (IsListPinnedLocked(typeof(TKind), parentKey))
                {
                    return;
                }
                this._listCached.Ensure(typeof(TKind)).Add(parentKey);
                this._listCachedUntil.Ensure(typeof(TKind))[parentKey] = NewExpiry();
                this._deletedFromListCache.Get(typeof(TKind))?.Remove(parentKey);
                this._listCacheUpdateRequired.Get(typeof(TKind))?.Remove(parentKey);
                if (listCacheContext != null)
                {
                    this._listCacheContexts.Ensure(typeof(TKind))[parentKey] = listCacheContext;
                }
                callbacks = GetCachedListUpdateCallbacksLocked<TKind>(parentKey, out list, out refetchCallbacks);
            }
            InvokeCallbacks(callbacks, list);
            InvokeCallbacks(refetchCallbacks);
        }

        // 親キーを列挙できない一覧を、まとめて取得済みにする。1 件も届かなかった一覧も「空」と分かる
        public void SetListGroupCached<TKind>(Func<string, bool> containsParentKey)
        {
            var kind = typeof(TKind);
            lock (_syncRoot)
            {
                var now = UnixTime.ToUnixTime(DateTime.UtcNow);
                var group = new CachedListGroup { Contains = containsParentKey, Until = NewExpiry() };
                var groups = this._cachedListGroups.Ensure(kind);
                groups.RemoveAll(v => v.Until < now);
                groups.Insert(0, group);
                foreach (var parentKey in (this._listCached.Get(kind) ?? Enumerable.Empty<string>()).Where(containsParentKey))
                {
                    this._listCachedUntil.Ensure(kind)[parentKey] = group.Until;
                }
                var deleted = this._deletedFromListCache.Get(kind);
                foreach (var parentKey in (deleted?.Keys ?? Enumerable.Empty<string>()).Where(containsParentKey).ToArray())
                {
                    deleted.Remove(parentKey);
                }
            }
        }

        // containsParentKey に当たる一覧を items で丸ごと入れ替え、明示的に消すまで残す。
        // items に無い一覧は、0 件なのか読めなかったのかを呼び手も区別できないので、未取得に戻す。
        // 同じキーは後のものを採る。戻り値は残した件数。
        // 入れ替えの途中の姿を見せないように、通知は callbacks に足すだけで、呼び手がまとめて InvokeCallbacks に渡す
        internal int ReplaceLists<TKind>(Func<string, bool> containsParentKey, IEnumerable<(string parentKey, string key, TKind obj)> items, List<Action> callbacks)
        {
            var kind = typeof(TKind);
            var count = 0;
            lock (_syncRoot)
            {
                var lists = items.GroupBy(v => v.parentKey).ToDictionary(v => v.Key, v => v.ToArray());
                foreach (var parentKey in ListParentKeysLocked(kind).Where(v => containsParentKey(v) && !lists.ContainsKey(v)))
                {
                    foreach (var key in this._cache.Get(kind)?.Get(parentKey)?.Keys ?? Enumerable.Empty<string>())
                    {
                        callbacks.AddRange(GetItemRefetchCallbacksLocked<TKind>(parentKey, key));
                    }
                    callbacks.AddRange(ClearListCacheLocked<TKind>(parentKey));
                }
                foreach (var pair in lists)
                {
                    var parentKey = pair.Key;
                    var before = this._cache.Get(kind)?.Get(parentKey) ?? new Dictionary<string, Tuple<object, long>>();
                    var after = new Dictionary<string, Tuple<object, long>>();
                    foreach (var (_, key, obj) in pair.Value)
                    {
                        after[key] = new Tuple<object, long>(obj, long.MaxValue);
                    }
                    count += after.Count;
                    this._cache.Ensure(kind)[parentKey] = after;
                    this._listCached.Ensure(kind).Add(parentKey);
                    this._listCachedUntil.Ensure(kind)[parentKey] = long.MaxValue;
                    this._deletedFromListCache.Get(kind)?.Remove(parentKey);
                    this._listCacheUpdateRequired.Get(kind)?.Remove(parentKey);

                    var changed = after.Where(v => !before.TryGetValue(v.Key, out var old) || old.Item1 == null || !old.Item1.Equals(v.Value.Item1)).ToArray();
                    var removed = before.Keys.Where(v => !after.ContainsKey(v)).ToArray();
                    foreach (var item in changed)
                    {
                        var value = (TKind)item.Value.Item1;
                        callbacks.AddRange(GetItemUpdateCallbacksLocked<TKind>(parentKey, item.Key).Select(callback => (Action)(() => callback(value))));
                    }
                    foreach (var key in removed)
                    {
                        callbacks.AddRange(GetItemRefetchCallbacksLocked<TKind>(parentKey, key));
                    }
                    if (changed.Length > 0 || removed.Length > 0)
                    {
                        var list = after.Values.Select(v => (TKind)v.Item1).ToArray();
                        callbacks.AddRange(GetListUpdateCallbacksLocked<TKind>(parentKey).Select(callback => (Action)(() => callback(list))));
                    }
                }
            }
            return count;
        }

        // ReplaceLists で入れた一覧か。全件がそろっていて期限も無いので、ほかの応答に付いてきたモデルや、
        // 先に始まっていた一覧の取得では書き換えない。書き換えると、その 1 件の期限で一覧ごと消える
        private bool IsListPinnedLocked(Type kind, string parentKey)
        {
            return this._listCachedUntil.Get(kind)?.TryGetValue(parentKey, out var until) == true && until == long.MaxValue;
        }

        private static long NewExpiry()
        {
            return UnixTime.ToUnixTime(DateTime.UtcNow) + 1000 * 60 * Gs2.DefaultCacheMinutes;
        }

        private bool IsListCachedLocked(Type kind, string parentKey)
        {
            if (this._listCached.Get(kind)?.Contains(parentKey) == true)
            {
                return true;
            }
            var now = UnixTime.ToUnixTime(DateTime.UtcNow);
            var group = this._cachedListGroups.Get(kind)?.FirstOrDefault(
                v => v.Until >= now && !v.ClearedParentKeys.Contains(parentKey) && v.Contains(parentKey)
            );
            if (group == null)
            {
                return false;
            }
            this._listCached.Ensure(kind).Add(parentKey);
            this._listCachedUntil.Ensure(kind)[parentKey] = group.Until;
            return true;
        }

        public void ClearListCache<TKind>(string parentKey)
        {
            Action[] callbacks;
            lock (_syncRoot)
            {
                callbacks = ClearListCacheLocked<TKind>(parentKey);
            }
            InvokeCallbacks(callbacks);
        }

        public void RequireListCacheUpdate<TKind>(string parentKey)
        {
            Action[] callbacks;
            lock (_syncRoot)
            {
                this._listCacheUpdateRequired.Ensure(typeof(TKind)).Add(parentKey);
                callbacks = this._listCacheContexts.Get(typeof(TKind))?.Get(parentKey) == null
                    ? ClearListCacheLocked<TKind>(parentKey)
                    : GetListRefetchCallbacksLocked<TKind>(parentKey);
            }
            InvokeCallbacks(callbacks);
        }

        public void ClearListCache<TKind>()
        {
            lock (_syncRoot)
            {
                this._cachedListGroups.Remove(typeof(TKind));
            }
            foreach (var parentKey in ListParentKeys<TKind>())
            {
                ClearListCache<TKind>(parentKey);
            }
        }

        public void RequireListCacheUpdate<TKind>()
        {
            foreach (var parentKey in ListParentKeys<TKind>())
            {
                RequireListCacheUpdate<TKind>(parentKey);
            }
        }

        private string[] ListParentKeys<TKind>()
        {
            lock (_syncRoot)
            {
                return ListParentKeysLocked(typeof(TKind));
            }
        }

        private string[] ListParentKeysLocked(Type kind)
        {
            return (this._cache.Get(kind)?.Keys ?? Enumerable.Empty<string>())
                .Concat(this._listCached.Get(kind) ?? Enumerable.Empty<string>())
                .Concat(this._listCacheUpdateCallback.Get(kind)?.Keys ?? Enumerable.Empty<string>())
                .Distinct()
                .ToArray();
        }

        private Action[] ClearListCacheLocked<TKind>(string parentKey)
        {
            this._cache.Get(typeof(TKind))?.Get(parentKey)?.Clear();
            PruneCacheLocked(typeof(TKind), parentKey);
            this._listCached.Get(typeof(TKind))?.Remove(parentKey);
            this._listCacheUpdateRequired.Get(typeof(TKind))?.Remove(parentKey);
            this._listCacheContexts.Get(typeof(TKind))?.Remove(parentKey);
            this._listCachedUntil.Get(typeof(TKind))?.Remove(parentKey);
            this._deletedFromListCache.Get(typeof(TKind))?.Remove(parentKey);
            foreach (var group in this._cachedListGroups.Get(typeof(TKind)) ?? Enumerable.Empty<CachedListGroup>())
            {
                group.ClearedParentKeys.Add(parentKey);
            }
            return GetListRefetchCallbacksLocked<TKind>(parentKey);
        }

        private Action[] GetListRefetchCallbacksLocked<TKind>(string parentKey)
        {
            var kind = typeof(TKind);
            return this._listCacheUpdateCallback.Get(kind)?.Get(parentKey)?
                       .Where(entry => entry.Value.Item2 != null)
                       .Select(entry => GuardList(kind, parentKey, entry.Key, entry.Value.Item2))
                       .ToArray()
                   ?? Array.Empty<Action>();
        }

        private Action<TKind[]>[] GetListUpdateCallbacksLocked<TKind>(string parentKey)
        {
            var kind = typeof(TKind);
            return this._listCacheUpdateCallback.Get(kind)?.Get(parentKey)?
                       .Where(entry => entry.Value.Item1 is Action<TKind[]>)
                       .Select(entry => GuardList(kind, parentKey, entry.Key, (Action<TKind[]>)entry.Value.Item1))
                       .ToArray()
                   ?? Array.Empty<Action<TKind[]>>();
        }

        private bool IsListSubscribed(Type kind, string parentKey, ulong callbackId)
        {
            lock (_syncRoot)
            {
                return this._listCacheUpdateCallback.Get(kind)?.Get(parentKey)?.ContainsKey(callbackId) == true;
            }
        }

        private bool IsItemSubscribed(Type kind, string parentKey, string key, ulong callbackId)
        {
            lock (_syncRoot)
            {
                return this._cacheUpdateCallback.Get(kind)?.Get(parentKey)?.Get(key)?.ContainsKey(callbackId) == true;
            }
        }

        private Action GuardList(Type kind, string parentKey, ulong callbackId, Action callback)
        {
            return () => { if (IsListSubscribed(kind, parentKey, callbackId)) callback(); };
        }

        private Action<T> GuardList<T>(Type kind, string parentKey, ulong callbackId, Action<T> callback)
        {
            return value => { if (IsListSubscribed(kind, parentKey, callbackId)) callback(value); };
        }

        private Action GuardItem(Type kind, string parentKey, string key, ulong callbackId, Action callback)
        {
            return () => { if (IsItemSubscribed(kind, parentKey, key, callbackId)) callback(); };
        }

        private Action<T> GuardItem<T>(Type kind, string parentKey, string key, ulong callbackId, Action<T> callback)
        {
            return value => { if (IsItemSubscribed(kind, parentKey, key, callbackId)) callback(value); };
        }

        private Action<TKind[]>[] GetCachedListUpdateCallbacksLocked<TKind>(
            string parentKey,
            out TKind[] list,
            out Action[] refetchCallbacks
        )
        {
            list = null;
            refetchCallbacks = Array.Empty<Action>();
            var callbacks = GetListUpdateCallbacksLocked<TKind>(parentKey);
            if (callbacks.Length == 0 ||
                !IsListCachedLocked(typeof(TKind), parentKey) ||
                !TryGetListForceLocked(parentKey, out list, out refetchCallbacks))
            {
                list = null;
                return Array.Empty<Action<TKind[]>>();
            }
            return callbacks;
        }

        private Action<TKind>[] GetItemUpdateCallbacksLocked<TKind>(string parentKey, string key)
        {
            var kind = typeof(TKind);
            return this._cacheUpdateCallback.Get(kind)?.Get(parentKey)?.Get(key)?
                       .Where(entry => entry.Value.Item1 is Action<TKind>)
                       .Select(entry => GuardItem(kind, parentKey, key, entry.Key, (Action<TKind>)entry.Value.Item1))
                       .ToArray()
                   ?? Array.Empty<Action<TKind>>();
        }

        private Action[] GetItemRefetchCallbacksLocked<TKind>(string parentKey, string key)
        {
            var kind = typeof(TKind);
            return this._cacheUpdateCallback.Get(kind)?.Get(parentKey)?.Get(key)?
                       .Where(entry => entry.Value.Item2 != null)
                       .Select(entry => GuardItem(kind, parentKey, key, entry.Key, entry.Value.Item2))
                       .ToArray()
                   ?? Array.Empty<Action>();
        }

        public bool IsListCached<TKind>(string parentKey)
        {
            lock (_syncRoot)
            {
                return IsListCachedLocked(typeof(TKind), parentKey);
            }
        }

        private bool IsListCacheUpdateRequiredLocked<TKind>(string parentKey)
        {
            return this._listCacheUpdateRequired.Get(typeof(TKind))?.Contains(parentKey) == true;
        }

        public void Put<TKind>(string parentKey, string key, TKind obj, long ttl)
        {
            if (ttl == 0)
            {
                ttl = NewExpiry();
            }
            PutCore(parentKey, key, obj, ttl, false);
        }

        // 一覧が取得済みで、そこに無いと分かっているときだけ入れる。期限は一覧に合わせる
        public bool PutIfKnownAbsent<TKind>(string parentKey, string key, TKind obj)
        {
            return PutCore(parentKey, key, obj, 0, true);
        }

        private bool IsListCompleteLocked(Type kind, string parentKey, out long until)
        {
            until = 0;
            return IsListCachedLocked(kind, parentKey) &&
                   this._listCachedUntil.Get(kind)?.TryGetValue(parentKey, out until) == true &&
                   until >= UnixTime.ToUnixTime(DateTime.UtcNow) &&
                   this._listCacheUpdateRequired.Get(kind)?.Contains(parentKey) != true;
        }

        private bool IsKnownAbsentLocked(Type kind, string parentKey, string key, out long until)
        {
            return IsListCompleteLocked(kind, parentKey, out until) &&
                   this._deletedFromListCache.Get(kind)?.Get(parentKey)?.Contains(key) != true &&
                   this._cache.Get(kind)?.Get(parentKey)?.ContainsKey(key) != true;
        }

        // keyPrefix で始まるキーが 1 件も無いと分かっているか
        public bool IsKnownAbsentByPrefix<TKind>(string parentKey, string keyPrefix)
        {
            var kind = typeof(TKind);
            lock (_syncRoot)
            {
                return IsListCompleteLocked(kind, parentKey, out _) &&
                       this._deletedFromListCache.Get(kind)?.Get(parentKey)?.Any(v => v.StartsWith(keyPrefix, StringComparison.Ordinal)) != true &&
                       this._cache.Get(kind)?.Get(parentKey)?.Keys.Any(v => v.StartsWith(keyPrefix, StringComparison.Ordinal)) != true;
            }
        }

        private bool PutCore<TKind>(string parentKey, string key, TKind obj, long ttl, bool onlyIfKnownAbsent)
        {
            Action<TKind>[] itemCallbacks = Array.Empty<Action<TKind>>();
            Action<TKind[]>[] listCallbacks = Array.Empty<Action<TKind[]>>();
            TKind[] list = null;
            Action[] listRefetchCallbacks = Array.Empty<Action>();
            lock (_syncRoot)
            {
                if (onlyIfKnownAbsent && !IsKnownAbsentLocked(typeof(TKind), parentKey, key, out ttl))
                {
                    return false;
                }
                if (IsListPinnedLocked(typeof(TKind), parentKey))
                {
                    return false;
                }
                var parent = this._cache.Ensure(typeof(TKind)).Ensure(parentKey);
                var exists = parent.ContainsKey(key);
                var changed = !exists || parent[key].Item1 == null || !parent[key].Item1.Equals(obj);
                parent[key] = new Tuple<object, long>(obj, ttl);
                if (changed)
                {
                    itemCallbacks = GetItemUpdateCallbacksLocked<TKind>(parentKey, key);
                    listCallbacks = GetCachedListUpdateCallbacksLocked<TKind>(parentKey, out list, out listRefetchCallbacks);
                }
            }
            InvokeCallbacks(itemCallbacks, obj);
            InvokeCallbacks(listCallbacks, list);
            InvokeCallbacks(listRefetchCallbacks);
            return true;
        }

        public void Delete<TKind>(string parentKey, string key) => DeleteUnless<TKind>(parentKey, key, null);

        // Check and delete under one lock. Get() would itself trigger a refetch on expiry.
        internal void DeleteUnless<TKind>(string parentKey, string key, Func<TKind, bool> keep)
        {
            var listRefetchCallbacks = Array.Empty<Action>();
            lock (_syncRoot)
            {
                if (keep != null && _cache.Get(typeof(TKind))?.Get(parentKey)?.TryGetValue(key, out var entry) == true &&
                    entry.Item2 >= UnixTime.ToUnixTime(DateTime.UtcNow) && entry.Item1 is TKind item && keep(item))
                {
                    return;
                }
                if (IsListPinnedLocked(typeof(TKind), parentKey))
                {
                    // 1 件だけ消すと、欠けた一覧が期限なしで残る。一覧ごと取り直させる
                    listRefetchCallbacks = ClearListCacheLocked<TKind>(parentKey);
                }
                this._cache.Get(typeof(TKind))?.Get(parentKey)?.Remove(key);
                PruneCacheLocked(typeof(TKind), parentKey);
                if (IsListCachedLocked(typeof(TKind), parentKey))
                {
                    this._deletedFromListCache.Ensure(typeof(TKind)).Ensure(parentKey).Add(key);
                }
            }
            InvokeCallbacks(listRefetchCallbacks);
            NotifyDeleteCallbacks<TKind>(parentKey, key);
        }

        private void PruneCacheLocked(Type kind, string parentKey)
        {
            if (!this._cache.TryGetValue(kind, out var parents) ||
                !parents.TryGetValue(parentKey, out var entries) ||
                entries.Count != 0)
            {
                return;
            }
            parents.Remove(parentKey);
            if (parents.Count == 0)
            {
                this._cache.Remove(kind);
            }
        }

        private void NotifyDeleteCallbacks<TKind>(string parentKey, string key)
        {
#if UNITY_2017_1_OR_NEWER && GS2_ENABLE_UNITASK
            async UniTaskVoid Invoke() {
                await UniTask.SwitchToMainThread();
                InvokeDeleteCallbacks<TKind>(parentKey, key);
            }
            Invoke().Forget();
#else
            InvokeDeleteCallbacks<TKind>(parentKey, key);
#endif
        }

        private void InvokeDeleteCallbacks<TKind>(string parentKey, string key)
        {
            Action<TKind[]>[] listCallbacks;
            TKind[] list;
            Action[] listRefetchCallbacks;
            Action[] itemCallbacks;
            lock (_syncRoot)
            {
                listCallbacks = GetCachedListUpdateCallbacksLocked<TKind>(parentKey, out list, out listRefetchCallbacks);
                itemCallbacks = GetItemRefetchCallbacksLocked<TKind>(parentKey, key);
            }

            InvokeCallbacks(listCallbacks, list);
            InvokeCallbacks(listRefetchCallbacks);
            InvokeCallbacks(itemCallbacks);
        }

        private static long _callbackId;

        public ulong Subscribe<TKind>(string parentKey, string key, Action<TKind> subscribe, Action reFetch)
        {
            var callbackId = (ulong)Interlocked.Increment(ref _callbackId);
            lock (_syncRoot) {
                this._cacheUpdateCallback.Ensure(typeof(TKind)).Ensure(parentKey).Ensure(key).Add(callbackId, new Tuple<object, Action>(subscribe, reFetch));
                return callbackId;
            }
        }

        public void Unsubscribe<TKind>(string parentKey, string key, ulong callbackId)
        {
            lock (_syncRoot) {
                var kind = typeof(TKind);
                if (!this._cacheUpdateCallback.TryGetValue(kind, out var parents) ||
                    !parents.TryGetValue(parentKey, out var entries) ||
                    !entries.TryGetValue(key, out var callbacks))
                {
                    return;
                }
                callbacks.Remove(callbackId);
                if (callbacks.Count == 0)
                {
                    entries.Remove(key);
                }
                if (entries.Count == 0)
                {
                    parents.Remove(parentKey);
                }
                if (parents.Count == 0)
                {
                    this._cacheUpdateCallback.Remove(kind);
                }
            }
        }

        public ulong ListSubscribe<TKind>(string parentKey, Action<TKind[]> subscribe, Action reFetch)
        {
            var callbackId = (ulong)Interlocked.Increment(ref _callbackId);
            lock (_syncRoot) {
                this._listCacheUpdateCallback.Ensure(typeof(TKind)).Ensure(parentKey).Add(callbackId, new Tuple<object, Action>(subscribe, reFetch));
                return callbackId;
            }
        }

        public void ListUnsubscribe<TKind>(string parentKey, ulong callbackId)
        {
            lock (_syncRoot) {
                var kind = typeof(TKind);
                if (!this._listCacheUpdateCallback.TryGetValue(kind, out var parents) ||
                    !parents.TryGetValue(parentKey, out var callbacks))
                {
                    return;
                }
                callbacks.Remove(callbackId);
                if (callbacks.Count == 0)
                {
                    parents.Remove(parentKey);
                }
                if (parents.Count == 0)
                {
                    this._listCacheUpdateCallback.Remove(kind);
                }
            }
        }

        public Tuple<TKind, bool> Get<TKind>(string parentKey, string key)
        {
            var expired = false;
            var listRefetchCallbacks = Array.Empty<Action>();
            lock (_syncRoot)
            {
                var cache = this._cache.Get(typeof(TKind))?.Get(parentKey);
                if (cache != null && cache.TryGetValue(key, out var cachedValue))
                {
                    var obj = cachedValue.Item1;
                    var ttl = cachedValue.Item2;
                    if (ttl >= UnixTime.ToUnixTime(DateTime.UtcNow))
                    {
                        return new Tuple<TKind, bool>((TKind) obj, true);
                    }

                    expired = true;
                    listRefetchCallbacks = ClearListCacheLocked<TKind>(parentKey);
                }
                else if (IsListPinnedLocked(typeof(TKind), parentKey))
                {
                    return new Tuple<TKind, bool>(default, true);
                }
            }

            if (expired)
            {
                InvokeCallbacks(listRefetchCallbacks);
                NotifyDeleteCallbacks<TKind>(parentKey, key);
            }

            return new Tuple<TKind, bool>(default, false);
        }

        // 無いと分かっていれば、NotFound を覚えているときと同じ (null, true) を返す。
        public Tuple<TKind, bool> GetOrKnownAbsent<TKind>(string parentKey, string key, bool isKeyComplete = true)
        {
            var cached = Get<TKind>(parentKey, key);
            if (cached.Item2 || !isKeyComplete)
            {
                return cached;
            }
            lock (_syncRoot)
            {
                return IsKnownAbsentLocked(typeof(TKind), parentKey, key, out _)
                    ? new Tuple<TKind, bool>(default, true)
                    : cached;
            }
        }

        public AsyncLock GetLockObject<TKind>(string parentKey, string key)
        {
            var kind = typeof(TKind);
            var entry = AcquireLockObject(kind, parentKey, key);
            return new AsyncLock(
                entry.Semaphore,
                () => ReleaseLockObject(kind, parentKey, key, entry),
                () =>
                {
                    var nextEntry = AcquireLockObject(kind, parentKey, key);
                    return Tuple.Create(
                        nextEntry.Semaphore,
                        (Action)(() => ReleaseLockObject(kind, parentKey, key, nextEntry))
                    );
                }
            );
        }

        private CacheLockEntry AcquireLockObject(Type kind, string parentKey, string key)
        {
            lock (_syncRoot)
            {
                var entries = this._lockObjects.Ensure(kind).Ensure(parentKey);
                CacheLockEntry entry;
                if (!entries.TryGetValue(key, out entry))
                {
                    entry = entries[key] = new CacheLockEntry();
                }
                ++entry.ReferenceCount;
                return entry;
            }
        }

        private void ReleaseLockObject(Type kind, string parentKey, string key, CacheLockEntry entry)
        {
            lock (_syncRoot)
            {
                if (--entry.ReferenceCount != 0 ||
                    !this._lockObjects.TryGetValue(kind, out var parents) ||
                    !parents.TryGetValue(parentKey, out var entries) ||
                    !entries.TryGetValue(key, out var currentEntry) ||
                    !ReferenceEquals(currentEntry, entry))
                {
                    return;
                }
                entries.Remove(key);
                if (entries.Count == 0)
                {
                    parents.Remove(parentKey);
                }
                if (parents.Count == 0)
                {
                    this._lockObjects.Remove(kind);
                }
            }
        }

        public TKind[] List<TKind>(string parentKey)
        {
            return TryGetList<TKind>(parentKey, out var list, out var listCacheContext) ? list : Array.Empty<TKind>();
        }

        public bool TryGetList<TKind>(string parentKey, out TKind[] list)
        {
            Action[] callbacks = Array.Empty<Action>();
            bool result;
            lock (_syncRoot)
            {
                if (!IsListCachedLocked(typeof(TKind), parentKey))
                {
                    list = null;
                    return false;
                }
                result = TryGetListForceLocked(parentKey, out list, out callbacks);
            }
            InvokeCallbacks(callbacks);
            return result;
        }

        // listCacheContext は RequireListCacheUpdate() が呼ばれたあとのみ値が代入されます
        public bool TryGetList<TKind>(string parentKey, out TKind[] list, out object listCacheContext)
        {
            Action[] callbacks = Array.Empty<Action>();
            bool result;
            lock (_syncRoot)
            {
                if (!IsListCachedLocked(typeof(TKind), parentKey))
                {
                    list = null;
                    listCacheContext = null;
                    return false;
                }

                result = TryGetListForceLocked(parentKey, out list, out callbacks);
                listCacheContext = result && IsListCacheUpdateRequiredLocked<TKind>(parentKey)
                    ? this._listCacheContexts.Get(typeof(TKind))?.Get(parentKey)
                    : null;
            }
            InvokeCallbacks(callbacks);
            return result;
        }
        
        public TKind[] ListForce<TKind>(string parentKey)
        {
            return TryGetListForce<TKind>(parentKey, out var list) ? list : Array.Empty<TKind>();
        }

        public bool TryGetListForce<TKind>(string parentKey, out TKind[] list)
        {
            Action[] callbacks;
            bool result;
            lock (_syncRoot)
            {
                result = TryGetListForceLocked(parentKey, out list, out callbacks);
            }
            InvokeCallbacks(callbacks);
            return result;
        }

        internal static void InvokeCallbacks(IEnumerable<Action> callbacks)
        {
            foreach (var callback in callbacks)
            {
                try
                {
                    callback.Invoke();
                }
                catch (System.Exception)
                {
                    // Cache observers are independent and must not change the result of a completed update.
                }
            }
        }

        private static void InvokeCallbacks<T>(IEnumerable<Action<T>> callbacks, T value)
        {
            foreach (var callback in callbacks)
            {
                try
                {
                    callback.Invoke(value);
                }
                catch (System.Exception)
                {
                    // Cache observers are independent and must not change the result of a completed update.
                }
            }
        }

        private bool TryGetListForceLocked<TKind>(string parentKey, out TKind[] list, out Action[] callbacks)
        {
            var now = UnixTime.ToUnixTime(DateTime.UtcNow);
            if (!this._cache.TryGetValue(typeof(TKind), out var parents) ||
                !parents.TryGetValue(parentKey, out var entries))
            {
                if (this._listCachedUntil.Get(typeof(TKind))?.TryGetValue(parentKey, out var until) == true && until < now)
                {
                    callbacks = ClearListCacheLocked<TKind>(parentKey);
                    list = null;
                    return false;
                }
                callbacks = Array.Empty<Action>();
                list = Array.Empty<TKind>();
                return true;
            }

            // Runs for every item put into a subscribed list, so walk the entries only once.
            var values = new TKind[entries.Count];
            var count = 0;
            foreach (var entry in entries.Values)
            {
                if (entry.Item2 < now)
                {
                    callbacks = ClearListCacheLocked<TKind>(parentKey);
                    list = null;
                    return false;
                }
                if (entry.Item1 != null)
                {
                    values[count++] = (TKind)entry.Item1;
                }
            }
            if (count != values.Length)
            {
                Array.Resize(ref values, count);
            }

            callbacks = Array.Empty<Action>();
            list = values;
            return true;
        }

    }
    
    static class ExtensionMethods
    {
        public static TValue Get<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue = default)
        {
            return dictionary != null && dictionary.TryGetValue(key, out var value) ? value : defaultValue;
        }

        public static TValue Ensure<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key) where TValue : new()
        {
            return dictionary.TryGetValue(key, out var value) ? value : dictionary[key] = new TValue();
        }
    }
}
