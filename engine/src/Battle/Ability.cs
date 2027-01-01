using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class Ability : Entity.FriendComponent, IEffectSource, IProjectileSource, IActionNodeSource, IBuffSource, IPtrObject, ISpecialAudioSignalSource, RandomExtensions.IPRDRandomEntity
{
    public System.Action onCastStart;
    public FinishCallbackDelegate onCastFinish;
    public TargetSelector _selector;
    public Metadata _metadata;
    public string _overrideSignalId;
    public bool _interruptAbilityOnDetach;
    public bool _attachPassiveBuffsOnDummy;
    public ObjectPtr<Entity> m_owner;
    public bool m_isCasting;
    public uint m_castStartFrameCnt;
    public FinishCallbackDelegate m_onCastedOnce;
    public PeriodicTimer m_cooldownTimer;
    public List<uint> m_passiveBuffUids;
    public bool m_isPRDEntityHashAllocated;
    public RandomExtensions.PRDEntityHash m_prdEntityHash;

    public virtual bool affectedBySlowDown
    {
        [Rva(0x60d490)] get { return false; }
    }
    public uint instanceUid
    {
        [Rva(0x60d970)] get { return m_owner.cachedUid; }
    }
    public PlayerSide playerSide
    {
        [Rva(0x60e110)] get { throw new NoImpl(0x60e110); }
    }
    public uint abilityUniqueId { get; set; }
    public abstract Category category { get; }
    public FamilyGroup familyGroup
    {
        [Rva(0x60d840)] get { return options.familyGroup; }
    }
    public Blackboard blackboard { get; set; }
    public string signalId
    {
        [Rva(0x60e430)] get { return options.signalId; }
    }
    public string extraDataId
    {
        [Rva(0x60d7e0)] get { return options.signalId; }
    }
    public string rangeId
    {
        [Rva(0x60e1c0)] get { return options.rangeId; }
    }
    public string searchName
    {
        [Rva(0x60e350)] get { return string.IsNullOrEmpty(_metadata.namedAsAlias) ? name : _metadata.namedAsAlias; }
    }
    public Entity owner
    {
        [Rva(0x60dfd0)] get { return m_owner.Lock(); }
    }
    public Context context
    {
        [Rva(0x60d610)] get { return BattleController.instance.context; }
    }
    public virtual TargetSelector selector
    {
        [Rva(0x60e3d0)] get { return _selector; }
    }
    public virtual IDrawableRange rangeToShow
    {
        [Rva(0x60e280)] get { return _selector; }
    }
    public abstract FP cooldown { get; }
    public FP remainingTime
    {
        [Rva(0x60e2e0)] get { return m_cooldownTimer.m_remainingTime; }
    }
    public FP cooldownProgress
    {
        [Rva(0x60d690)] get { if (m_cooldownTimer.m_periodTime==(FP)0) return (FP)1f; return TSMath.Max(FP.Zero,TSMath.Min(FP.One, (FP)1 - m_cooldownTimer.m_remainingTime / m_cooldownTimer.m_periodTime)); }
    }
    public FP periodTime
    {
        [Rva(0x60e0a0)] get { return m_cooldownTimer.m_periodTime; }
    }
    public abstract bool allowNoTarget { get; }
    public bool isCastable
    {
        [Rva(0x60dac0)] get { throw new NoImpl(0x60dac0); }
    }
    public virtual bool isReady
    {
        [Rva(0x60dd50)] get { return isAttached && category==Category.ACTIVE && m_cooldownTimer.isReady && !isAffecting; }
    }
    public bool isReadyIgnoreAttachAndCooldown
    {
        [Rva(0x60dc90)] get { return category == Category.ACTIVE && !isAffecting; }
    }
    public bool isCooledDown
    {
        [Rva(0x60dc00)] get { throw new NoImpl(0x60dc00); }
    }
    public virtual bool isAffecting
    {
        [Rva(0x60d9d0)] get { return m_isCasting; }
    }
    public bool isCasting
    {
        [Rva(0x60dba0)] get { return m_isCasting; }
        [Rva(0x60e730)] set { m_isCasting = value; }
    }
    public bool isAttached { get; set; }
    public virtual bool canSelectCamouflageTarget
    {
        [Rva(0x60d5b0)] get { return false; }
    }
    public List<uint> passiveBuffUids
    {
        [Rva(0x60e040)] get { return m_passiveBuffUids; }
    }
    public virtual FP escapeTime
    {
        [Rva(0x60d760)] get { return (FP)0; }
    }
    public virtual SourceApplyWay applyWay
    {
        [Rva(0x60d4f0)] get { return SourceApplyWay.NONE; }
    }
    public Options options { get; set; }
    public abstract ActionPurposeMask purposeMask { get; }
    public virtual bool isPredelay
    {
        [Rva(0x608b70)] get { return false; }
    }
    public bool damageMissFlag { get; set; }
    public FinishReason abilityFinishReason { get; set; }
    public virtual bool ignorePalsyInterrupt { get; }
    [Rva(0x60c8d0)] public void SetData(Entity owner, Options options) { abilityUniqueId = BattleController.GenNextUniqueId(); DoSetData(owner,options); }
    [Rva(0x60b1b0)] public virtual void DoSetData(Entity owner, Options options) { m_owner=owner; if(options.blackboard==null)blackboard=new Blackboard();else if(string.IsNullOrEmpty(_metadata.blackboardPrefix))blackboard=new Blackboard(options.blackboard);else blackboard=options.blackboard.GenerateBlackboardWithPrefix(_metadata.blackboardPrefix);options.blackboard=blackboard;if(!string.IsNullOrEmpty(_overrideSignalId))options.signalId=string.IsNullOrEmpty(options.signalId)?_overrideSignalId:HGString.Format("{0}.{1}",options.signalId,_overrideSignalId);this.options=options;if(_selector!=null)_selector.SetData(blackboard); }
    [Rva(0x60cc90)] public virtual void UpdateBlackboard(Blackboard extraBlackboard) { throw new NoImpl(0x60cc90); }
    [Rva(0x60a570)] public virtual void AssignBlackboard(string blackboardKey, FP value) { blackboard.Assign(blackboardKey,(float)value); }
    [Rva(0x60a660)] public virtual void AssignBlackboard(string blackboardKey, string value) { throw new NoImpl(0x60a660); }
    [Rva(0x60d1b0)] public virtual void UpdateSelector() { if (_selector != null) _selector.SetData(blackboard); }
    [Rva(0x60a750)] public void Attach(Entity owner) { if (!isAttached) DoAttach(owner); }
    [Rva(0x60aaa0)] public void Detach() { if (isAttached) DoDetach(); }
    [Rva(0x60b130)] public void DoReset() { Reset(); }
    [Rva(0x60ab70)] public virtual void DoAttach(Entity owner) { AttachAbilityToEntity(owner,this); m_owner=owner; Reset(); if (!(owner is Unit unit && unit.isDummy && !_attachPassiveBuffsOnDummy)) AddPassiveBuffs(); isAttached=true; OnAttached(); }
    [Rva(0x60adf0)] public virtual void DoDetach() { var o=owner;if(o!=null&&_interruptAbilityOnDetach)InterruptIfNot();if(o!=null)DetachAbilityFromEntity(o,this);else DLog.LogError(string.Format("Abilitiy [{0}]'s owner should not be null in Detach().",name));ClearPassiveBuffs();CleanupForNextCast();OnDetached();isAttached=false; }
    [Rva(0x60c1c0)] public virtual void OnOwnerLocated() { }
    public abstract bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack);
    public abstract bool CastDirectly(FinishCallbackDelegate finishCb, bool firstAttack);
    public abstract bool CastToInputPosition(Vector2 inputPos, FinishCallbackDelegate finishCb, bool firstAttack);
    [Rva(0x60bda0)] public virtual bool InterruptIfNot() { return FinishIfNot(FinishReason.INTERRUPTED,false); }
    [Rva(0x60b070)] public virtual bool DoFinish(FinishReason reason, bool resetCd) { return FinishIfNot(reason,resetCd); }
    [Rva(0x60c670)] public virtual void ResetCooldown(bool waitFirstPeriod) { m_cooldownTimer.m_remainingTime = waitFirstPeriod ? m_cooldownTimer.m_periodTime : (FP)0; }
    [Rva(0x60d030)] public void UpdateCooldown(bool waitFirstPeriod) { m_cooldownTimer.m_periodTime=TSMath.Max((FP)0,cooldown); m_cooldownTimer.m_remainingTime=waitFirstPeriod ? m_cooldownTimer.m_periodTime : (FP)0; }
    [Rva(0x60d0f0)] public virtual void UpdateCooldown(FP newPeriod, bool waitFirstPeriod, bool keepPassedTime) { if(keepPassedTime)m_cooldownTimer.ResetButKeepPastTime(newPeriod);else m_cooldownTimer.Reset(newPeriod,waitFirstPeriod); }
    [Rva(0x60cb60)] public virtual bool TrySetCooldownRemainingProgress(FP remainingProgress) { throw new NoImpl(0x60cb60); }
    [Rva(0x60ce20)] public void UpdateCooldownToMatch(Ability another, bool resetPeriodToMatch) { if(another==null) return; if(resetPeriodToMatch) m_cooldownTimer.Reset(another.m_cooldownTimer.m_periodTime,false); m_cooldownTimer.m_remainingTime=TSMath.Min(another.m_cooldownTimer.m_remainingTime,m_cooldownTimer.m_periodTime); }
    [Rva(0x60cae0)] public virtual void StopAffect() { InterruptIfNot(); }
    [Rva(0x60cf30)] public void UpdateCooldownWhenFinish(FinishReason reason, bool resetCd) { if(resetCd)m_cooldownTimer.Reset(true);else if((int)reason==3 && CheckAtPreCastPhase())m_cooldownTimer.Reset(false); }
    [Rva(0x60be30)] public bool IsOnFirstCastFrame() { return BattleController.fixedFrameCnt == m_castStartFrameCnt; }
    [Rva(0x60c760)] public virtual void Reset() { if (selector != null) selector.Reset(m_owner.Lock(),this,null); m_cooldownTimer.m_periodTime=TSMath.Max((FP)0,cooldown); m_cooldownTimer.m_remainingTime=(FP)0; }
    [Rva(0x60a840)] public virtual void CleanupForNextCast() { BattleController.StopAllBattleCoroutines(this,true); m_onCastedOnce = null; m_isCasting = false; m_castStartFrameCnt = 0; }
    public abstract IList<BuffData> GetPassiveBuffs();
    public abstract IList<BuffData> GetActiveBuffs();
    public abstract IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile);
    [Rva(0x60ba10)] public virtual IList<IAbilityAttachment> GetAbilityAttachments() { if (owner==null) return null; return owner.m_abilityAttachments[Convert.ToInt32(options.familyGroup)]; }
    [Rva(0x60b8d0)] public virtual void GatherEffects(List<string> effects) { throw new NoImpl(0x60b8d0); }
    [Rva(0x608a70)] public virtual void GatherProjectiles(List<string> projectiles) { }
    public abstract void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results);
    [Rva(0x60b7e0)] public virtual void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x60b7e0); }
    [Rva(0x60b950)] public virtual void GatherPassiveBuffs(List<BuffData> results) { throw new NoImpl(0x60b950); }
    [Rva(0x60c140)] public virtual void OnCastStart() { onCastStart?.Invoke(); }
    public abstract void OnCastEnd(FinishReason reason);
    public abstract void OnAttached();
    public abstract void OnDetached();
    [Rva(0x60c280)] public virtual void OnTick(FP deltaTime) { m_cooldownTimer.Update(deltaTime); }
    [Rva(0x608ae0)] public virtual void OnOverload() { }
    [Rva(0x60c0e0)] public virtual void OnAttackTimeChanged(FP newValue) { }
    [Rva(0x60c220)] public virtual void OnSlowDownChanged() { }
    [Rva(0x60bfa0)] public virtual void OnAbilityExtendUpdated(FP extend) { if (selector != null) selector.OnAbilityExtendUpdated(extend); }
    [Rva(0x60c330)] public virtual void PreloadSpecialAudioSignals(string abilityId, string tmplId, Action<string, string> preloader) { }
    [Rva(0x6089b0)] public virtual bool CheckAtPreCastPhase() { return false; }
    [Rva(0x60b580)] public virtual bool FinishIfNot(FinishReason reason, bool resetCd) { if (!m_isCasting) return false; var once=m_onCastedOnce; CleanupForNextCast(); OnCastEnd(reason); if(resetCd) m_cooldownTimer.Reset(true); else if (reason==FinishReason.TARGET_DEAD && CheckAtPreCastPhase()) m_cooldownTimer.Reset(false); onCastFinish?.Invoke(this,reason,resetCd); once?.Invoke(this,reason,resetCd); return true; }
    [Rva(0x60a250)] public virtual void AddPassiveBuffs() { var buffs=GetPassiveBuffs(); if (buffs==null) return; for (int i=0; i<buffs.Count; i++) { var target=m_owner.Lock(); if (target!=null) { var added=target.AddBuff(buffs[i], owner, this, blackboard, null, null, null); if (added != null) m_passiveBuffUids.Add(added.instanceUid); } } }
    [Rva(0x60a960)] public virtual void ClearPassiveBuffs() { if (BattleUtil.ValidAndAliveOrDying(m_owner)) m_owner.Lock().RemoveBuffs(m_passiveBuffUids); m_passiveBuffUids.Clear(); }
    [Rva(0x60c3c0)] public virtual void PreprocessActionsForProjectile(IList<Torappu.Battle.Action.ActionNode> actions) { var source=owner; if(source==null) return; int n=actions?.Count ?? 0; for (int i=0;i<n;i++) if(actions[i] is Torappu.Battle.Action.IDamageOrHealSourceNode) ((Torappu.Battle.Action.IDamageOrHealSourceNode)actions[i]).PreprocessForProjectile(source); }
    [Rva(0x60c5f0)] public void RegisterFinishCallbackOnce(FinishCallbackDelegate func) { m_onCastedOnce = func; }
    [Rva(0x60a8f0)] public void ClearFinishCallbackOnce() { m_onCastedOnce = null; }
    [Rva(0x60ca30)] public void StartCastingInternal() { m_isCasting=true; m_castStartFrameCnt=BattleController.fixedFrameCnt; OnCastStart(); }
    [Rva(0x60aa40)] public virtual void ClearProjectile() { }
    [Rva(0x60bba0)] public RandomExtensions.PRDEntityHash GetPRDEntityHash(RandomExtensions.PRDRandomCategory category) { throw new NoImpl(0x60bba0); }
    [Rva(0x60a4e0)] public int AllocatePRDEntitySubHash(RandomExtensions.PRDRandomCategory category, RandomExtensions.IPRDRandomEntity child) { return 0; }
    [Rva(0x60c700)] public void ResetPRDEntity() { throw new NoImpl(0x60c700); }
    [Rva(0x60bec0)] public void ModifyOptions(Options newOptions) { throw new NoImpl(0x60bec0); }
    [Rva(0x60d2d0)] public Ability() { throw new NoImpl(0x60d2d0); }

    public delegate void FinishCallbackDelegate(Ability ability, FinishReason reason, bool resetCd);

    public partial struct Options
    {
        public Blackboard blackboard;
        public string signalId;
        public string rangeId;
        public float rangeRadius;
        public FamilyGroup familyGroup;

    }

    public partial struct Metadata
    {
        public string namedAsAlias;
        public string blackboardPrefix;

    }

    public enum FamilyGroup
    {
        ATTACK = 0,
        COMBAT = 1,
        SKILL = 2,
        TALENT = 3,
        GENERAL = 4,
        E_NUM = 5,
    }

    public enum FamilyGroupMask
    {
        NONE = 0,
        ATTACK = 1,
        COMBAT = 2,
        SKILL = 4,
        TALENT = 8,
        GENERAL = 16,
        ATTACK_OR_COMBAT = 3,
        ALL = 31,
        EXCEPT_GENERAL = 15,
        ATTACK_OR_SKILL = 7,
    }

    public enum Category
    {
        NONE = 0,
        PASSIVE = 2,
        ACTIVE = 4,
    }

    public enum FinishReason
    {
        NORMAL_EXIT = 0,
        INTERRUPTED = 1,
        OWNER_DEAD = 2,
        TARGET_DEAD = 3,
        PALSY = 4,
    }
}
