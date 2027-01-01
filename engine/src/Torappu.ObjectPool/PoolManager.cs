using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.ObjectPool;

public partial class PoolManager : SingletonMonoBehaviour<PoolManager>, ISingletonNotAutoCreate
{
    public const int UNLOAD_POOL_PER_FRAME = 3;
    public const string NON_RESOURCE_PREFIX = "NON_RESOURCE#";
    public bool _usePoolManager;
    public bool _keepInNextScene;
    public bool _autoAddMissingPool;
    public ObjectConfig[] _scenePools;
    public bool m_keepInNextScene;
    public Option m_option;
    public IEnumerator m_unloadCoroutine;
    public Torappu.Resource.AbstractAssetLoader m_assetLoader;
    public Dictionary<string, GameObjectPool> m_pools;
    public Dictionary<string, GameObject> m_initialObjects;
    public ListDict<int, GameObjectPool> m_instanceIdToPoolMap;
    public Torappu.Resource.BaseAssetLoader m_baseAssetLoader;
    public static List<string> s_unloadCache;
    public static HashSet<string> s_keptConfigNames;
    public List<ReleasePolicyAssigner> m_policyAssignerList;
    public Coroutine m_releaseRoroutine;
    public Dictionary<string, float> m_nextPolicyCheckAt;
    public List<string> m_policyPools;
    public Dictionary<string, bool> m_disableBattleEffectShrinkPools;
    public int m_policyCursor;
    public const float CHECK_MIN_INTERVAL = 0.100000001f;
    public const int RELEASE_POOL_PER_FRAME = 3;
    public const int RELEASE_GOBJ_PER_FRAME = 8;

    public static PoolManager instance
    {
        [Rva(0x2ac2560)] get { throw new NoImpl(0x2ac2560); }
    }
    public bool usePoolManager
    {
        [Rva(0x2ac2690)] get { return _usePoolManager; }
    }
    public Torappu.Resource.AbstractAssetLoader assetLoader
    {
        [Rva(0x2ac24f0)] get { throw new NoImpl(0x2ac24f0); }
    }
    public bool isUnloading
    {
        [Rva(0x2ac2610)] get { throw new NoImpl(0x2ac2610); }
    }
    [Rva(0x2abeb60)] public void SetOption(Option option) { throw new NoImpl(0x2abeb60); }
    [Rva(0x2abd170)] public bool BattleOnly_RawRecycle(GameObject obj) { return _RecycleInternal(obj); }
    [Rva(0x2abeeb0)] public void UnloadPoolsWithKeptConfig(IList<ObjectConfig> keptConfigs) { throw new NoImpl(0x2abeeb0); }
    [Rva(0x2abe980)] public int ReleaseAllUnused() { throw new NoImpl(0x2abe980); }
    [Rva(0x2abed50)] public void UnloadCachedAssetsWithoutPool() { throw new NoImpl(0x2abed50); }
    [Rva(0x2ac1c30)] public void _StopUnloadIfNecessary(bool showError)
    {
        if (m_unloadCoroutine == null) return;
        if (showError)
            DLog.LogError(LogChannel.BATTLE_RES, "Stop previous unload coroutine due to new load or unload request.");
        GameObjectUtil.StopCoroutineNested(this, m_unloadCoroutine);
        m_unloadCoroutine = null;
        _PruneAllPools();
    }
    [Rva(0x2abfc40)] public GameObjectPool _NewPool(ObjectConfig config) { switch(config.sourceType){case ObjectConfig.SourceType.RESOURCE:return _NewPool(config.assetName,config.poolOptions);case ObjectConfig.SourceType.PROTOTYPE:return _NewPool(config.prototype,config.poolOptions);}throw new NotImplementedException(); }
    [Rva(0x2abfe00)] public GameObjectPool _NewPool(GameObject prefab, GameObjectPool.Options options)
    {
        var closure = new __c__DisplayClass33_0 { __4__this = this, prefab = prefab };
        _StopUnloadIfNecessary(false);
        string poolKey = _GetNameOfPrefab(closure.prefab).ToLower();
        if (m_pools.ContainsKey(poolKey))
        {
            DLog.LogError(string.Format("There is already an ObjectPool of {0}, you must choose unique name", poolKey));
            return null;
        }
        if (options.container == null) options.container = _NewPoolContainer(closure.prefab.name);
        _OnBeforePoolAdded(poolKey, ref options);
        _ClearBattleEffectShrinkDisabled(poolKey);
        var pool = new GameObjectPool(closure.__NewPool_b__0, options);
        m_pools.Add(poolKey, pool);
        _SetPolicyDirty();
        return pool;
    }
    [Rva(0x2ac0160)] public GameObjectPool _NewPool(string name, GameObjectPool.Options options)
    {
        var closure = new __c__DisplayClass34_0 { __4__this = this, name = name };
        _StopUnloadIfNecessary(false);
        if (m_pools.ContainsKey(name))
        {
            DLog.LogError(string.Format("[PoolManager] There is already an ObjectPool of {0}, you must choose unique name", name));
            return null;
        }
        if (options.container == null) options.container = _NewPoolContainer(name);
        closure.poolName = name.ToLower();
        _OnBeforePoolAdded(closure.poolName, ref options);
        closure.battleEffectPrefab = null;
        if (m_option.enableRelease)
        {
            if (options.releasePolicy is BattleEffectReleasePolicy)
            {
                closure.battleEffectPrefab = _Assets.Prefab(name);
                _SetBattleEffectShrinkDisabled(closure.poolName, _ShouldDisableBattleEffectShrink(closure.battleEffectPrefab));
            }
            else _ClearBattleEffectShrinkDisabled(closure.poolName);
        }
        if (m_option.allowUnload && !m_initialObjects.ContainsKey(closure.poolName))
        {
            var prefab = closure.battleEffectPrefab ?? _Assets.Prefab(name);
            if (prefab != null) m_initialObjects.Add(closure.poolName, prefab);
        }
        var pool = new GameObjectPool(closure.__NewPool_b__0, options);
        m_pools.Add(closure.poolName, pool);
        _SetPolicyDirty();
        return pool;
    }
    [Rva(0x2ac1b10)] public bool _ShouldDisableBattleEffectShrink(GameObject prefab) { if (prefab == null) return false; var e = prefab.GetComponent<Torappu.Battle.Effects.ParticleEffect>(); return e != null && e.disableBattleEffectShrink; }
    [Rva(0x2abf660)] public bool _ContainsPool(string name) { throw new NoImpl(0x2abf660); }
    [Rva(0x2abf270)] public GameObject _AllocateInternal(string name, Vector3 position, Quaternion rotation, Transform parent)
    {
        if (!m_pools.TryGetValue(name, out GameObjectPool pool))
        {
            if (!_autoAddMissingPool)
            {
                DLog.LogError("[PoolManager] there is no pool for " + name);
                return null;
            }
            pool = _NewPool(name, GameObjectPool.Options.DEFAULT);
        }
        return pool.Allocate(position, rotation, parent);
    }
    [Rva(0x2abf030)] public GameObject _AllocateInternal(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent)
    {
        if (!m_pools.TryGetValue(_GetNameOfPrefab(prefab), out GameObjectPool pool))
        {
            if (!_autoAddMissingPool)
            {
                DLog.LogError("[PoolManager] there is no pool for " + prefab.name);
                return null;
            }
            pool = _NewPool(prefab, GameObjectPool.Options.DEFAULT);
        }
        return pool.Allocate(position, rotation, parent);
    }
    [Rva(0x2ac1670)] public bool _RecycleInternal(Component comp) { throw new NoImpl(0x2ac1670); }
    [Rva(0x2ac1750)] public bool _RecycleInternal(GameObject obj)
    {
        if (ObjectExtensions.IsDestroyedOrNull(obj)) return false;
        if (!m_instanceIdToPoolMap.TryGetValue(obj.GetInstanceID(), out GameObjectPool pool)) return false;
        return pool.Recycle(obj);
    }
    [Rva(0x2ac14b0)] public void _RecycleInternal(GameObject obj, float delay) { throw new NoImpl(0x2ac14b0); }
    [Rva(0x2ac12f0)] public void _RecycleInternal(Component comp, float delay) { if (comp != null) StartCoroutine(_RecycleAsync(comp, delay)); }
    [Rva(0x2ac11e0)] public IEnumerator _RecycleAsync(GameObject obj, float delay) { return new __RecycleAsync_d__43 { __4__this = this, obj = obj, delay = delay }; }
    [Rva(0x2ac10d0)] public IEnumerator _RecycleAsync(Component comp, float delay) { return new __RecycleAsync_d__44 { __4__this = this, comp = comp, delay = delay }; }
    [Rva(0x2ac1f30)] public static IEnumerator _WaitForFixedSeconds(float time) { return new __WaitForFixedSeconds_d__45(0) { time = time }; }
    [Rva(0x2abf800)] public string _GetNameOfPrefab(GameObject prefab) { return HGString.Concat(NON_RESOURCE_PREFIX, prefab.name); }
    [Rva(0x2abfaf0)] public Transform _NewPoolContainer(string name)
    {
        Transform container = new GameObject(name).transform;
        container.parent = transform;
        container.localPosition = Vector3.zero;
        return container;
    }
    [Rva(0x2abde30)] public override void OnInit() { throw new NoImpl(0x2abde30); }
    [Rva(0x2abdc40)] public override void OnDuplicated() { throw new NoImpl(0x2abdc40); }
    [Rva(0x2abd880)] public override void OnDestroy() { throw new NoImpl(0x2abd880); }
    [Rva(0x2ac0920)] public GameObject _OnNewObject(GameObject obj, GameObjectPool pool)
    {
        m_instanceIdToPoolMap[obj.GetInstanceID()] = pool;
        return obj;
    }
    [Rva(0x2ac0bf0)] public void _OnSceneUnloaded(UnityEngine.SceneManagement.Scene scene) { throw new NoImpl(0x2ac0bf0); }
    [Rva(0x2abf710)] public IEnumerator _DoUnloadUnused(IList<ObjectConfig> keptConfigs) { throw new NoImpl(0x2abf710); }
    [Rva(0x2ac0e20)] public void _PruneAllPools() { throw new NoImpl(0x2ac0e20); }
    [Rva(0x2ac0a00)] public void _OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode) { throw new NoImpl(0x2ac0a00); }
    [Rva(0x2abdd10)] public void OnEnable() { throw new NoImpl(0x2abdd10); }
    [Rva(0x2abdb20)] public void OnDisable() { throw new NoImpl(0x2abdb20); }
    [Rva(0x2abebf0)] public void Start() { throw new NoImpl(0x2abebf0); }
    [Rva(0x2abd3a0)] public static void LoadPool(ObjectConfig config) { if(instanceOrNull.usePoolManager)instanceOrNull._NewPool(config); }
    [Rva(0x2abd590)] public static void LoadPools(IList<ObjectConfig> configs) { throw new NoImpl(0x2abd590); }
    [Rva(0x2abd4f0)] public static void LoadPools(PreloadConfigAsset preloadConfig) { throw new NoImpl(0x2abd4f0); }
    [Rva(0x2abd200)] public static bool ContainsPool(string name) { return instanceOrNull.usePoolManager&&instanceOrNull.m_pools.ContainsKey(name); }
    [Rva(0x2abcd10)] public static GameObject Allocate(string name, Vector3 position, Quaternion rotation, Transform parent)
    {
        if (instanceOrNull.usePoolManager)
            return instanceOrNull._AllocateInternal(name, position, rotation, parent);
        GameObject prefab = Resource.ResourceManager.Load<GameObject>(name);
        if (prefab != null)
        {
            GameObject obj = UnityEngine.Object.Instantiate(prefab.gameObject);
            obj.transform.parent = parent;
            obj.transform.localPosition = position;
            obj.transform.localRotation = rotation;
            return obj;
        }
        return null;
    }
    [Rva(0x2abc9d0)] public static GameObject Allocate(string name, Vector3 position, Quaternion rotation) { return Allocate(name, position, rotation, null); }
    [Rva(0x2abcbd0)] public static GameObject Allocate(string name) { return Allocate(name, Vector3.zero, Quaternion.identity, null); }
    public static T Allocate<T>(string name, Vector3 position, Quaternion rotation, Transform parent) where T : Component { return _Got<T>(Allocate(name, position, rotation, parent), name); }
    public static T Allocate<T>(string name, Vector3 position, Quaternion rotation) where T : Component { return Allocate<T>(name, position, rotation, null); }
    public static T Allocate<T>(string name) where T : Component { return Allocate<T>(name, Vector3.zero, Quaternion.identity, null); }
    [Rva(0x2abc630)] public static GameObject Allocate(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent)
    {
        if (instanceOrNull.usePoolManager)
            return instanceOrNull._AllocateInternal(prefab, position, rotation, parent);
        GameObject obj = UnityEngine.Object.Instantiate(prefab);
        if (obj != null)
        {
            obj.transform.parent = parent;
            obj.transform.localPosition = position;
            obj.transform.localRotation = rotation;
        }
        return obj;
    }
    [Rva(0x2abcad0)] public static GameObject Allocate(GameObject prefab, Vector3 position, Quaternion rotation) { return Allocate(prefab, position, rotation, null); }
    [Rva(0x2abc890)] public static GameObject Allocate(GameObject prefab) { return Allocate(prefab, Vector3.zero, Quaternion.identity, null); }
    public static T Allocate<T>(Component comp, Vector3 position, Quaternion rotation, Transform parent) where T : Component { return _Got<T>(Allocate(comp.gameObject, position, rotation, parent), comp.name); }
    static T _Got<T>(GameObject obj, string name) where T : Component { if (obj == null) return null; var got = obj.GetComponent<T>(); if (got == null) { DLog.LogError(string.Format("[PoolManager] {0} has no component {1}!", name, typeof(T).Name)); return null; } if (got is IReusable r) r.OnAllocate(); return got; }
    public static T Allocate<T>(Component comp, Vector3 position, Quaternion rotation) where T : Component { return Allocate<T>(comp, position, rotation, null); }
    public static T Allocate<T>(Component comp) where T : Component { return Allocate<T>(comp, Vector3.zero, Quaternion.identity, null); }
    [Rva(0x2abe330)] public static bool Recycle(GameObject obj)
    {
        if (instanceOrNull.usePoolManager) return instanceOrNull._RecycleInternal(obj);
        UnityEngine.Object.Destroy(obj);
        return true;
    }
    [Rva(0x2abe070)] public static void Recycle(GameObject obj, float delay) { throw new NoImpl(0x2abe070); }
    [Rva(0x2abe460)] public static bool Recycle(Component comp)
    {
        if (comp is IReusable reusable) reusable.OnRecycle();
        return Recycle(comp.gameObject);
    }
    [Rva(0x2abe650)] public static void Recycle(Component comp, float delay)
    {
        if (instanceOrNull.usePoolManager)
        {
            instanceOrNull._RecycleInternal(comp, delay);
            return;
        }
        if (comp is IReusable reusable) reusable.OnRecycle();
        UnityEngine.Object.Destroy(comp.gameObject, delay);
    }
    [Rva(0x2ac1d30)] public void _TrySetupRelease() { throw new NoImpl(0x2ac1d30); }
    [Rva(0x2ac1a60)] public void _SetPolicyDirty() { m_policyPools.Clear(); }
    [Rva(0x2abf550)] public void _ClearRelase() { throw new NoImpl(0x2abf550); }
    [Rva(0x2ac1e90)] public void _TryStopRelease() { throw new NoImpl(0x2ac1e90); }
    [Rva(0x2ac1880)] public IEnumerator _RunReleasePolicies() { throw new NoImpl(0x2ac1880); }
    [Rva(0x2ac1950)] public void _SetBattleEffectShrinkDisabled(string poolKey, bool disabled) { if (string.IsNullOrEmpty(poolKey)) return; if (disabled) m_disableBattleEffectShrinkPools[poolKey] = true; else m_disableBattleEffectShrinkPools.Remove(poolKey); }
    [Rva(0x2abf490)] public void _ClearBattleEffectShrinkDisabled(string poolKey) { if (!string.IsNullOrEmpty(poolKey)) m_disableBattleEffectShrinkPools.Remove(poolKey); }
    [Rva(0x2abfa10)] public bool _IsBattleEffectShrinkDisabled(string poolKey) { throw new NoImpl(0x2abfa10); }
    [Rva(0x2abf8e0)] public void _InitPolicyAssignerIfNot() { throw new NoImpl(0x2abf8e0); }
    [Rva(0x2ac07b0)] public void _OnBeforePoolAdded(string poolKey, ref GameObjectPool.Options options)
    {
        if (options.releasePolicy != null) return;
        int count = CollectionExtensions.SafeCount(m_policyAssignerList);
        for (int i = 0; i < count; i++)
        {
            ReleasePolicyAssigner assigner = m_policyAssignerList[i];
            if (!assigner.TryMatch(poolKey)) continue;
            assigner.Assign(ref options);
            break;
        }
    }
    [Rva(0x2ac2100)] public PoolManager() { throw new NoImpl(0x2ac2100); }
    static PoolManager() { } // .cctor 0x2ac2000: static data is imported from original memory

    public partial struct ObjectConfig
    {
        public SourceType sourceType;
        public string assetName;
        public GameObject prototype;
        public GameObjectPool.Options poolOptions;

        public bool isResourcePool
        {
            [Rva(0x1ee4f70)] get { throw new NoImpl(0x1ee4f70); }
        }
        public bool isPrototypePool
        {
            [Rva(0x2abc610)] get { throw new NoImpl(0x2abc610); }
        }
        [Rva(0x2abc4d0)] public override string ToString() { throw new NoImpl(0x2abc4d0); }

        public enum SourceType
        {
            RESOURCE = 0,
            PROTOTYPE = 1,
        }
    }

    public partial struct Option
    {
        public bool allowUnload;
        public bool enableRelease;

    }
}
