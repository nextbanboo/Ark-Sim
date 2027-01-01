using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Act56SideBattleManagerIter2 : GlobalEnvSystem.EnvManager
{
    public const float DEFAULT_TRANSFER_SP_GAIN = 1f;
    public const float DEFAULT_TRANSFER_SP_HITRECOVER_BONUS = 1f;
    public const float DEFAULT_BASE_SP_RECOVERY_PER_SEC = 1f;
    public const float DEFAULT_SP_DEPLETION_PER_SEC = -0.75f;
    public const float DEFAULT_DREAMKEEPER_SP_TARGET = 1f;
    public const float DEFAULT_DCTMCN_TAUNT_LEVEL = -1f;
    public const float DEFAULT_SP_SKILL_BURST_DIVISOR = 5f;
    public const float DEFAULT_SP_SKILL_BURST_ADDEND = 1f;
    public const float DCTMCN_PROXY_ROUTE_WAIT_TIME = 99999f;
    public float _proxySpawnOffset;
    public string _chainLinkProjectileKey;
    public Ability _chainLinkProjectileAbility;
    public string _chainLinkEndEffectKey;
    public string _chainLinkEndAnimatorState;
    public List<LevelData.GlobalBuffData> _globalBuffs;
    public RuntimeConfig m_runtimeConfig;
    public Func<uint, bool> m_isBufferedSourceValid;
    public Func<uint, bool> m_isBufferedTargetValid;
    public Func<uint, uint, int> m_compareBufferedTargets;
    public Func<uint, uint, Act56SideChainStateMachine.CommitResult> m_tryCommitBufferedEdge;
    public Action<uint, uint> m_onBufferedCommit;
    public Action<uint> m_onBufferedSourceFinished;
    public long m_topologyRevision;
    public bool m_isDestroying;
    public Dictionary<string, float> m_envValues;
    public Act56SideProxyController m_proxyController;
    public Dictionary<uint, Character> m_characters;
    public List<uint> m_createdGlobalBuffUids;
    public Act56SideChainStateMachine m_chain;
    public Act56SideBufferedChainArbiter m_bufferedArbiter;
    public Act56SideChainLinkController m_chainLinks;
    public Act56SideIter2ExtraBattleInfo m_extraBattleInfo;
    public long m_tickIndex;

    public string debugDescription
    {
        [Rva(0x8639e0)] get { throw new NoImpl(0x8639e0); }
    }
    public CharacterDebugView[] charactersDebug
    {
        [Rva(0x863610)] get { throw new NoImpl(0x863610); }
    }
    public Act56SideProxyController proxyControllerDebug
    {
        [Rva(0x863e60)] get { return m_proxyController; }
    }
    public Act56SideChainStateMachine stateMachineDebug
    {
        [Rva(0x863f10)] get { return m_chain; }
    }
    public Act56SideBufferedChainArbiter bufferedArbiterDebug
    {
        [Rva(0x862d50)] get { return m_bufferedArbiter; }
    }
    public bool chainLinksSynchronized
    {
        [Rva(0x8635b0)] get { throw new NoImpl(0x8635b0); }
    }
    public ChainLinkProjectileDebugView[] chainLinkProjectilesDebug
    {
        [Rva(0x862db0)] get { throw new NoImpl(0x862db0); }
    }
    [Rva(0x85f2c0)] public string _GetCharacterDebugName(uint characterUid) { throw new NoImpl(0x85f2c0); }
    [Rva(0x85cbd0)] public bool _AreChainLinksSynchronized() { throw new NoImpl(0x85cbd0); }
    [Rva(0x85a620)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0x85a620); }
    [Rva(0x85a6d0)] public override void Init(GlobalEnvSystem system) { throw new NoImpl(0x85a6d0); }
    [Rva(0x85ea40)] public void _CreateProxyController() { throw new NoImpl(0x85ea40); }
    [Rva(0x8611c0)] public void _OnProxyCreated(Enemy proxy) { throw new NoImpl(0x8611c0); }
    [Rva(0x861330)] public void _OnProxyFinishing(Enemy proxy) { }
    [Rva(0x85b160)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x85b160); }
    [Rva(0x85ad30)] public override void OnEnvDestroy() { throw new NoImpl(0x85ad30); }
    [Rva(0x860ae0)] public void _OnEdgeCreated(Act56SideChainStateMachine.Edge edge) { throw new NoImpl(0x860ae0); }
    [Rva(0x860ca0)] public void _OnEdgeRemoved(Act56SideChainStateMachine.Edge edge) { throw new NoImpl(0x860ca0); }
    [Rva(0x862340)] public Act56SideChainStateMachine.CommitResult _TryCommitEdgeWithProjectile(uint sourceUid, uint targetUid) { throw new NoImpl(0x862340); }
    [Rva(0x85b890)] public bool TryCreateProxyForCharacter(Character character) { throw new NoImpl(0x85b890); }
    [Rva(0x85b980)] public bool TryFinishProxyForCharacter(Character character) { throw new NoImpl(0x85b980); }
    [Rva(0x85c7c0)] public bool TryRefreshCharacterState(Character character) { throw new NoImpl(0x85c7c0); }
    [Rva(0x85c870)] public bool TrySetDreamkeeperState(Character character, bool isDreamkeeper) { throw new NoImpl(0x85c870); }
    [Rva(0x85be70)] public bool TryHandleProxyDamage(Enemy proxy, ref Modifier modifier) { throw new NoImpl(0x85be70); }
    [Rva(0x85bab0)] public bool TryHandleHealing(Character target, Modifier modifier) { throw new NoImpl(0x85bab0); }
    [Rva(0x85b310)] public bool TryApplySkillStartBurst(Character source) { throw new NoImpl(0x85b310); }
    [Rva(0x860160)] public static bool _IsSkillBurstSourceValid(Character source) { throw new NoImpl(0x860160); }
    [Rva(0x85d530)] public FP _CalculateSkillStartBurstSp(FP spCost) { throw new NoImpl(0x85d530); }
    [Rva(0x861a90)] public void _RegisterOrRefreshCharacter(Character character) { throw new NoImpl(0x861a90); }
    [Rva(0x861850)] public void _RefreshMemberBenefits(Character character) { throw new NoImpl(0x861850); }
    [Rva(0x85d890)] public bool _CanSourceSelectProxy(Character attackSource, Enemy proxy) { throw new NoImpl(0x85d890); }
    [Rva(0x85d720)] public bool _CanResolvedSourceSelectTarget(Character source, Character target) { throw new NoImpl(0x85d720); }
    [Rva(0x85d600)] public bool _CanCreateNewEdge(Character source, Character target) { throw new NoImpl(0x85d600); }
    [Rva(0x85fe70)] public static bool _IsInChainCreationRange(Character source, Character target) { throw new NoImpl(0x85fe70); }
    [Rva(0x861600)] public bool _PassTargetStateFilters(Character target, bool ignoreFullSp) { throw new NoImpl(0x861600); }
    [Rva(0x861390)] public bool _PassRetainedSpTargetStateFilters(Character target, bool ignoreFullSp) { throw new NoImpl(0x861390); }
    [Rva(0x85f230)] public Character _GetBoundCharacter(Enemy proxy) { throw new NoImpl(0x85f230); }
    [Rva(0x862490)] public static bool _TryResolveChainSource(Character attackSource, out Character chainSource) { throw new NoImpl(0x862490); }
    [Rva(0x860320)] public static bool _IsValidChainCharacter(Character character) { throw new NoImpl(0x860320); }
    [Rva(0x8616c0)] public void _RecordBufferedCandidate(Character source, Character target, bool isDamage) { throw new NoImpl(0x8616c0); }
    [Rva(0x85d2b0)] public void _CacheBufferedCallbacks() { throw new NoImpl(0x85d2b0); }
    [Rva(0x85f8b0)] public bool _IsBufferedSourceValid(uint sourceId) { throw new NoImpl(0x85f8b0); }
    [Rva(0x85fb90)] public bool _IsBufferedTargetValid(uint targetId) { throw new NoImpl(0x85fb90); }
    [Rva(0x861f30)] public void _ResolveBufferedCandidates() { throw new NoImpl(0x861f30); }
    [Rva(0x85e220)] public int _CompareCandidateDeployment(uint leftId, uint rightId) { throw new NoImpl(0x85e220); }
    [Rva(0x8608d0)] public void _OnBufferedCommit(uint sourceId, uint targetId) { throw new NoImpl(0x8608d0); }
    [Rva(0x85e0e0)] public void _ClearPendingState(uint sourceId) { throw new NoImpl(0x85e0e0); }
    [Rva(0x862130)] public Act56SideChainStateMachine.CommitResult _TryCommitCreation(Character source, Character target, bool isDamage) { throw new NoImpl(0x862130); }
    [Rva(0x8617b0)] public void _RefreshCommittedEdgeBenefits(Character source, Character target) { throw new NoImpl(0x8617b0); }
    [Rva(0x85f4e0)] public void _GrantCreationTransfer(Character source, Character target, bool isDamage) { throw new NoImpl(0x85f4e0); }
    [Rva(0x85f590)] public void _GrantEdgeTransfer(Character source, Character target, bool isDamage) { throw new NoImpl(0x85f590); }
    [Rva(0x85f630)] public void _GrantTransferSp(Character source, Character target, bool isDamage) { throw new NoImpl(0x85f630); }
    [Rva(0x861c90)] public void _RemoveCharacter(uint characterUid) { throw new NoImpl(0x861c90); }
    [Rva(0x8600f0)] public static bool _IsMoveLikeRespawn(Entity.FinishReason reason) { throw new NoImpl(0x8600f0); }
    [Rva(0x85f1b0)] public void _FinishProxy(uint characterUid) { throw new NoImpl(0x85f1b0); }
    [Rva(0x85f0b0)] public void _FinishAllProxies() { throw new NoImpl(0x85f0b0); }
    [Rva(0x85c970)] public static void _ApplyProxyTauntLevel(Enemy proxy, float tauntLevel) { throw new NoImpl(0x85c970); }
    [Rva(0x85e470)] public static int _CompareDeploymentOrder(Character left, Character right) { throw new NoImpl(0x85e470); }
    [Rva(0x85efd0)] public static BuffData _CreateProxyTransferBuffData() { throw new NoImpl(0x85efd0); }
    [Rva(0x8605e0)] public void _LoadEnvValues() { throw new NoImpl(0x8605e0); }
    [Rva(0x85cc40)] public void _BuildRuntimeConfig() { throw new NoImpl(0x85cc40); }
    [Rva(0x862040)] public static FP _ToFiniteFp(float value, float fallback) { throw new NoImpl(0x862040); }
    [Rva(0x85e5b0)] public void _CreateGlobalBuffs() { throw new NoImpl(0x85e5b0); }
    [Rva(0x8604f0)] public void _LoadEnvValue(string key, float defaultValue) { throw new NoImpl(0x8604f0); }
    [Rva(0x85f420)] public float _GetEnvValue(string key) { throw new NoImpl(0x85f420); }
    [Rva(0x862630)] public Act56SideBattleManagerIter2() { throw new NoImpl(0x862630); }
    [Rva(0x85c960)] public float __CreateProxyController_b__55_0() { throw new NoImpl(0x85c960); }

    public partial struct RuntimeConfig
    {
        public bool enableBufferedChain;
        public bool disableCreationTransfer;
        public bool disableZeroHealCreation;
        public bool enableZeroHealSpTransfer;
        public bool enableSingleDreamkeeperRecovery;
        public bool rejectSpRecoveryStoppedTargets;
        public bool disableSpBurst;
        public FP transferSpGain;
        public FP transferSpHitRecoverBonus;
        public FP memberSpRecoveryCompensation;
        public FP memberDozeResistance;
        public float proxyTauntLevel;
        public FP skillBurstDivisor;
        public FP skillBurstAddend;

    }

    public sealed partial class CharacterDebugView
    {
        public string name { get; set; }
        public bool alive { get; set; }
        public bool isDreamkeeper { get; set; }
        public Act56SideChainStateMachine.NodeState state { get; set; }
        public string predecessor { get; set; }
        public string successor { get; set; }
        public bool hasLiveProxy { get; set; }
        public int bufferedCandidateCount { get; set; }
        public string debugDescription
        {
            [Rva(0x876670)] get { throw new NoImpl(0x876670); }
        }
        [Rva(0x876080)] public CharacterDebugView(Act56SideBattleManagerIter2 manager, Character character) { throw new NoImpl(0x876080); }
        protected CharacterDebugView() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class ChainLinkProjectileDebugView
    {
        public string sourceName { get; set; }
        public string targetName { get; set; }
        public bool hasTopologyEdge { get; set; }
        public bool hasProjectileEntry { get; set; }
        public bool projectileIsValid { get; set; }
        public string projectileName { get; set; }
        public string remainingTime { get; set; }
        public string debugDescription
        {
            [Rva(0x875de0)] get { throw new NoImpl(0x875de0); }
        }
        [Rva(0x875c00)] public ChainLinkProjectileDebugView(string sourceName, string targetName, ObjectPtr<Projectile> projectile, bool hasTopologyEdge) { throw new NoImpl(0x875c00); }
        protected ChainLinkProjectileDebugView() { } // Placeholder: for subclasses and for loading snapshots
    }
}
