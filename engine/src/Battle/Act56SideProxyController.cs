using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public sealed partial class Act56SideProxyController
{
    public static FP PROXY_HATRED_RANK_GAP;
    public static FP PROXY_MAX_HATRED_OFFSET;
    public Settings m_settings;
    public Func<Character, bool> m_isOwnerValid;
    public Func<Character, Enemy, bool> m_canSourceSelectProxy;
    public Func<float> m_getTauntLevel;
    public Action<Enemy, float> m_applyTauntLevel;
    public Dictionary<uint, Enemy> m_ownerProxyMap;
    public Dictionary<uint, Character> m_proxyOwnerMap;
    public Dictionary<uint, int> m_proxyHatredRankMap;
    public Action<Enemy> onProxyCreated;
    public Action<Enemy> onProxyFinishing;

    public string debugDescription
    {
        [Rva(0x86d0a0)] get { throw new NoImpl(0x86d0a0); }
    }
    public ProxyBindingDebugView[] bindingsDebug
    {
        [Rva(0x86cc60)] get { throw new NoImpl(0x86cc60); }
    }
    [Rva(0x86c950)] public Act56SideProxyController(Settings settings, Func<Character, bool> isOwnerValid, Func<Character, Enemy, bool> canSourceSelectProxy, Func<float> getTauntLevel, Action<Enemy, float> applyTauntLevel) { throw new NoImpl(0x86c950); }
    [Rva(0x86b530)] public bool TryCreate(Character owner, float spawnOffset) { throw new NoImpl(0x86b530); }
    [Rva(0x86bcd0)] public bool TrySync(Character owner) { throw new NoImpl(0x86bcd0); }
    [Rva(0x86bbb0)] public bool TryFinish(Character owner) { throw new NoImpl(0x86bbb0); }
    [Rva(0x86bb10)] public bool TryFinish(uint ownerUid) { throw new NoImpl(0x86bb10); }
    [Rva(0x86b0a0)] public void FinishAll() { throw new NoImpl(0x86b0a0); }
    [Rva(0x86b040)] public bool ContainsOwner(uint ownerUid) { throw new NoImpl(0x86b040); }
    [Rva(0x86bbd0)] public bool TryGetProxy(Character owner, out Enemy proxy) { throw new NoImpl(0x86bbd0); }
    [Rva(0x86b410)] public Character GetBoundOwner(Enemy proxy) { throw new NoImpl(0x86b410); }
    [Rva(0x86b260)] public int GetAliveProxyCount() { throw new NoImpl(0x86b260); }
    [Rva(0x86bfc0)] public bool _IsOwnerValid(Character owner) { throw new NoImpl(0x86bfc0); }
    [Rva(0x86c5b0)] public void _RemoveBinding(uint ownerUid, Enemy proxy, bool finishEntity) { throw new NoImpl(0x86c5b0); }
    [Rva(0x86c4a0)] public void _ReleaseProxy(Enemy proxy, bool finishEntity) { throw new NoImpl(0x86c4a0); }
    [Rva(0x86bfe0)] public void _RefreshProxyHatredRanks() { throw new NoImpl(0x86bfe0); }
    [Rva(0x86c690)] public bool _TryGetProxyHatredOffset(Enemy proxy, out FP offset) { throw new NoImpl(0x86c690); }
    [Rva(0x86bed0)] public static int _CompareDeploymentOrder(Character left, Character right) { throw new NoImpl(0x86bed0); }
    static Act56SideProxyController() { } // .cctor 0x86c8a0: static data is imported from original memory
    protected Act56SideProxyController() { } // Placeholder: for subclasses and for loading snapshots

    public sealed partial class Settings
    {
        public string proxyEnemyKey { get; set; }
        public string hitRangeProviderId { get; set; }
        public string hatredOffsetProviderId { get; set; }
        public float routeWaitTime { get; set; }
        public bool passHitRangeWhenProxyUnavailable { get; set; }
        public string debugDescription
        {
            [Rva(0x877bb0)] get { throw new NoImpl(0x877bb0); }
        }
        [Rva(0x877b30)] public Settings(string proxyEnemyKey, string hitRangeProviderId, string hatredOffsetProviderId, float routeWaitTime, bool passHitRangeWhenProxyUnavailable) { throw new NoImpl(0x877b30); }
        protected Settings() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class ProxyBindingDebugView
    {
        public string ownerName { get; set; }
        public string proxyName { get; set; }
        public bool ownerAvailable { get; set; }
        public bool proxyAlive { get; set; }
        public bool reverseBindingMatches { get; set; }
        public int hatredRank { get; set; }
        public string debugDescription
        {
            [Rva(0x8770d0)] get { throw new NoImpl(0x8770d0); }
        }
        [Rva(0x876ee0)] public ProxyBindingDebugView(Character owner, Enemy proxy, uint expectedOwnerUid, int hatredRank) { throw new NoImpl(0x876ee0); }
        protected ProxyBindingDebugView() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class ProxyHitRangeProvider : Entity.ITileHitRangeProvider, Entity.IHitRangeProvider
    {
        public ObjectPtr<Enemy> m_proxy;
        public Act56SideProxyController m_controller;

        public string providerId
        {
            [Rva(0x877a40)] get { throw new NoImpl(0x877a40); }
        }
        [Rva(0x877980)] public ProxyHitRangeProvider(Enemy proxy, Act56SideProxyController controller) { throw new NoImpl(0x877980); }
        [Rva(0x8775a0)] public bool IsInHitRange(Entity.HitRangeOption option) { throw new NoImpl(0x8775a0); }
        [Rva(0x877760)] public bool IsInTileHitRange(Entity.HitRangeOption option) { throw new NoImpl(0x877760); }
        [Rva(0x8778f0)] public bool IsTargetIn(Entity.HitRangeOption option) { throw new NoImpl(0x8778f0); }
        protected ProxyHitRangeProvider() { } // Placeholder: for subclasses and for loading snapshots
    }
}
