using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class BasicSkill : MonoBehaviour, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>, IEffectSource, IProjectileSource, IBuffSource, IActionNodeSource
{
    // Look it up once and remember it. Objects loaded from a snapshot do not run Awake, so identity is the array itself
    Behaviour[] _provOf; SkillDataProvider _prov;
    SkillDataProvider _Provider() { if (m_behaviours == null || !ReferenceEquals(_provOf, m_behaviours)) { _prov = GetBehaviour<SkillDataProvider>(); _provOf = m_behaviours; } return _prov; }
    bool _Under(out FP ratio) { var p = remainingProgress; var o = overloadRatio; ratio = FP.Zero; if (p > o) return false; ratio = p / o; return true; }
    public int _maxTriggerTime;
    public bool _allowSpRecoveryWhenAffecting;
    public bool _limitGlobalTriggerTime;
    public bool _hidden;
    public bool _showSpBarEvenHidden;
    public bool _showSpAsBulletMode;
    public bool _showSpRatioAsProgress;
    public bool _playCharWordVoice;
    public bool _playCharWordWithPassiveType;
    public bool _earlyVoice;
    public bool _canCastWithNoSp;
    public bool _canSilenced;
    public bool _canUseInAbnormalState;
    public int _defaultModeIndex;
    public int _attackBlackboardModeIndex;
    public int[] _extraAttackBlackboardModeIndices;
    public int _rangeIdModeIndex;
    public int[] _extraRangeIdModeIndices;
    public RangeIdUsage _rangeIdUsageType;
    public bool _writeDurationToAttackBlackboard;
    public bool _attachSignalIds;
    public Ability[] _extraAbilities;
    public bool _useEscapeTime;
    public bool _earlySkillFinishAtAttackFinished;
    public bool _stopAffectOnInterrupt;
    public bool _showProgressToNext;
    public bool _hideSkillStackCount;
    public bool _hideHudSkillStackCount;
    public bool _playSkillBeginAnim;
    public bool _forceAnimFaceToDefault;
    public string _beginAnim;
    public string _beginAnimDown;
    public string[] _beginEffect;
    public bool _useFaceVector;
    public TargetValidator _beginAnimValidator;
    public TargetValidator _availableValidator;
    public int m_triggerCnt;
    public int m_rangeIdModeIndex;
    public bool m_waitForSkillEnd;
    public bool m_isEarlyFinished;
    public bool m_isOverloaded;
    public bool m_playCharWordWithPassiveType;
    public int m_costMinSp;
    public bool m_castWithNoSp;
    public Character m_owner;
    public SkillData m_data;
    public Blackboard m_attackBlackboard;
    public Ability m_ability;
    public bool m_registeredAsModifier;
    public int m_maxTriggerTime;
    public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_beginEffects;
    public Behaviour[] m_behaviours;
    public Torappu.Battle.Skills.ChantBeforeSkill m_chantBehavior;
    public System.Action m_startSkill;
    public CoroutineId m_startSkillCoroutine;
    public string m_beginAnim;
    public string m_beginAnimDown;

    public bool isOverloaded
    {
        [Rva(0x9cdb70)] get { return m_isOverloaded; }
    }
    public long attributeMask
    {
        [Rva(0x9cca90)] get { return 0; }
    }
    public int triggerCnt
    {
        [Rva(0x9cf550)] get { return m_triggerCnt; }
    }
    public long abnormalFlagMask
    {
        [Rva(0x9cc920)] get { return _allowSpRecoveryWhenAffecting ? 0L : 2L; }
    }
    public long abnormalImmuneMask
    {
        [Rva(0x9cc9d0)] get { return 0; }
    }
    public long abnormalAntiMask
    {
        [Rva(0x9cc800)] get { return 0; }
    }
    public long abnormalComboMask
    {
        [Rva(0x9cc8c0)] get { return 0; }
    }
    public long abnormalComboImmuneMask
    {
        [Rva(0x9cc860)] get { return 0; }
    }
    public virtual bool showSpAsBulletMode
    {
        [Rva(0x9cf190)] get { return _showSpAsBulletMode; }
    }
    public virtual bool recoverSpWhenAffecting
    {
        [Rva(0x9ceb90)] get { return _allowSpRecoveryWhenAffecting; }
    }
    public int defaultModeIndex
    {
        [Rva(0x9cd160)] get { return _defaultModeIndex; }
    }
    public bool useAttackBlackboardModeIndex
    {
        [Rva(0x9cf5b0)] get { throw new NoImpl(0x9cf5b0); }
    }
    public virtual bool stateUninterruptible
    {
        [Rva(0x9cf4f0)] get { return false; }
    }
    public bool ownerCanUseSkill
    {
        [Rva(0x9cdfe0)] get { if(m_owner==null) return false; if(!ownerNotInAbnormalState && ((!_canUseInAbnormalState && !owner.isSkillActivatableInAbnormal) || m_owner.isSilenced)) return false; return m_owner.isSkillActivatable && !m_owner.isInDyingState; }
    }
    public bool ownerNotInAbnormalState
    {
        [Rva(0x9ce280)] get { return !m_owner.inAbnormalState; }
    }
    public bool ownerCanUseInAbnormalState
    {
        [Rva(0x9cdef0)] get { throw new NoImpl(0x9cdef0); }
    }
    public bool ownerSkillActivatable
    {
        [Rva(0x9ce2f0)] get { throw new NoImpl(0x9ce2f0); }
    }
    public bool chantSuspendable
    {
        [Rva(0x9cd070)] get { return isInChant && m_chantBehavior.suspendable; }
    }
    public virtual bool isAffecting
    {
        [Rva(0x9cd7a0)] get { var b=_Provider(); if(b!=null && b.hookProgress) return b.isAffecting; return ability.isAffecting; }
    }
    public PlayerSide cachedOperationSide { get; set; }
    public virtual bool shouldCastLikeAttack
    {
        [Rva(0x9cf0d0)] get { return false; }
    }
    public virtual bool shouldChangeToChargeColor
    {
        [Rva(0x9cf130)] get { return false; }
    }
    public virtual bool overrideAudioSignalId
    {
        [Rva(0x9c4390)] get { return false; }
    }
    public FP overloadRatio
    {
        [Rva(0x9cde30)] get { return (FP)(isOverloadSkill?0.5f:0f); }
    }
    public bool alwaysShowSpCount
    {
        [Rva(0x9cca30)] get { return _showSpRatioAsProgress; }
    }
    public virtual FP remainingTime
    {
        [Rva(0x9c5420)] get { return m_ability==null?FP.Zero:ability.remainingTime; }
    }
    public virtual FP remainingProgress
    {
        [Rva(0x9cee60)] get { var provider=_Provider();if(provider!=null && provider.hookProgress)return provider.remainingProgress;if(_showSpRatioAsProgress && owner!=null)return MathUtil.Clamp01(owner.sp/(FP)owner.maxSp);if(m_ability==null)return FP.Zero;return (FP)1f-ability.cooldownProgress; }
    }
    public virtual FP remainingOverloadProgress
    {
        [Rva(0x9cec50)] get { if(!isOverloadSkill || ability==null || !_Under(out var ratio))return FP.Zero;return ratio>FP.One?FP.One:(ratio<FP.Zero?FP.Zero:ratio); }
    }
    public int availableCnt
    {
        [Rva(0x9ccaf0)] get { if(m_data.spCost<1)return 0;return FP.Floor(m_owner.sp/(FP)data.spCost).AsInt(); }
    }
    public virtual FP progressToReady
    {
        [Rva(0x9ce530)] get { throw new NoImpl(0x9ce530); }
    }
    public virtual bool spCostZero
    {
        [Rva(0x9cf1f0)] get { throw new NoImpl(0x9cf1f0); }
    }
    public Blackboard blackboard { get; set; }
    public Ability ability
    {
        [Rva(0x9cc7a0)] get { return m_ability; }
    }
    public virtual Ability.FamilyGroup familyGroup
    {
        [Rva(0x9cd340)] get { return Ability.FamilyGroup.SKILL; }
    }
    public virtual IDrawableRange rangeToShow
    {
        [Rva(0x9ce840)] get { if(!forceToShowRange && string.IsNullOrEmpty(data.rangeId))return null;if(m_ability!=null && ability.rangeToShow!=null)return ability.rangeToShow;if(m_owner!=null && _rangeIdModeIndex>=0)return owner.GetRangeOfMode(m_rangeIdModeIndex);return owner.defaultMode.rangeToShow; }
    }
    public bool playCharWordVoice
    {
        [Rva(0x9ce410)] get { return _playCharWordVoice; }
    }
    public bool playCharWordWithPassiveType
    {
        [Rva(0x9ce470)] get { return m_playCharWordWithPassiveType; }
    }
    public bool earlyVoice
    {
        [Rva(0x9cd1c0)] get { return _earlyVoice; }
    }
    public bool canCastWithNoSp
    {
        [Rva(0x9ccee0)] get { return _canCastWithNoSp || m_castWithNoSp; }
    }
    public virtual bool spEnough
    {
        [Rva(0x9cf310)] get { if(m_owner==null) return false; if(m_costMinSp<0 && canCastWithNoSp) return true; FP sp=owner.sp; return (FP)(m_costMinSp<0 ? data.spCost : m_costMinSp)-MathUtil.FP_LARGE_EPS < sp; }
    }
    public virtual bool canSkipReduceSp
    {
        [Rva(0x9c3b80)] get { return false; }
    }
    public virtual bool forceToShowRange
    {
        [Rva(0x9cd3a0)] get { return false; }
    }
    public virtual bool forceUseBaseShowRange
    {
        [Rva(0x9cd400)] get { return false; }
    }
    public virtual bool isUsedUp
    {
        [Rva(0x9cdc30)] get { return m_maxTriggerTime>=0 && m_maxTriggerTime<=(_limitGlobalTriggerTime ? owner.sharedData.skillTriggerCnt : m_triggerCnt); }
    }
    public bool registeredAsModifier
    {
        [Rva(0x9cebf0)] get { return m_registeredAsModifier; }
        [Rva(0x9cf820)] set { if(m_registeredAsModifier==value)return;m_registeredAsModifier=value;var attrs=m_owner.attributes;if(value)attrs.AddModifier(this);else attrs.RemoveModifier(this); }
    }
    public bool useRangeIdModeIndex
    {
        [Rva(0x9cf610)] get { throw new NoImpl(0x9cf610); }
    }
    public SkillData data
    {
        [Rva(0x9cd100)] get { return m_data; }
    }
    public bool hidden
    {
        [Rva(0x9cd680)] get { return _hidden; }
    }
    public bool needToDisplay
    {
        [Rva(0x9cddb0)] get { throw new NoImpl(0x9cddb0); }
    }
    public bool needToDisplaySpBar
    {
        [Rva(0x9cdce0)] get { throw new NoImpl(0x9cdce0); }
    }
    public virtual bool isRemoteControlled
    {
        [Rva(0x9cdbd0)] get { return false; }
    }
    public virtual bool hideProgressFlag
    {
        [Rva(0x9cd740)] get { return false; }
    }
    public virtual bool hasPlayedBeginAnim
    {
        [Rva(0x9cd4f0)] get { return false; }
    }
    public RangeIdUsage rangeidUsageType
    {
        [Rva(0x9ceb30)] get { return _rangeIdUsageType; }
    }
    public Character owner
    {
        [Rva(0x9ce3b0)] get { return m_owner; }
    }
    public FP escapeTime
    {
        [Rva(0x9cd220)] get { return _useEscapeTime && ability!=null ? ability.escapeTime : FP.Zero; }
    }
    public bool playSkillBeginAnim
    {
        [Rva(0x9ce4d0)] get { return _playSkillBeginAnim; }
    }
    public bool hasSkillBeginAnim
    {
        [Rva(0x9cd550)] get { return (_beginAnimValidator==null || _beginAnimValidator.Validate(owner)) && (_playSkillBeginAnim || (bool)m_chantBehavior); }
    }
    public virtual string beginAnim
    {
        [Rva(0x9ccc60)] get { if(!string.IsNullOrEmpty(m_beginAnimDown) && owner!=null && owner.direction==SharedConsts.Direction.DOWN)return m_beginAnimDown;return m_beginAnim; }
    }
    public bool hasChant
    {
        [Rva(0x9cd460)] get { return (bool)m_chantBehavior; }
    }
    public float chantProgress
    {
        [Rva(0x9ccfb0)] get { throw new NoImpl(0x9ccfb0); }
    }
    public bool isInChant
    {
        [Rva(0x9cd970)] get { return m_chantBehavior!=null && m_chantBehavior.isInChant; }
    }
    public bool isInExtraChant
    {
        [Rva(0x9cda50)] get { throw new NoImpl(0x9cda50); }
    }
    public Torappu.Battle.Skills.ChantBeforeSkill chantBehaviour
    {
        [Rva(0x9ccf50)] get { return m_chantBehavior; }
    }
    public virtual bool canCastCheck
    {
        [Rva(0x9cce70)] get { return !isInChant; }
    }
    public virtual string[] beginEffect
    {
        [Rva(0x9ccd50)] get { return _beginEffect; }
    }
    public bool writeDurationToAttackBlackboard
    {
        [Rva(0x9cf670)] get { return _writeDurationToAttackBlackboard; }
    }
    public virtual bool isOverloadSkill
    {
        [Rva(0x9cdb10)] get { return false; }
    }
    public virtual bool isAvailableToShowStackCount
    {
        [Rva(0x9cd910)] get { return _hideSkillStackCount == false; }
    }
    public bool hideHudSkillStackCount
    {
        [Rva(0x9cd6e0)] get { return _hideHudSkillStackCount; }
    }
    [Rva(0x9c7970)] public int GetDefaultModeIndex(Character owner) { var provider=GetBehaviour<SkillDataProvider>(); if(provider!=null) {int i=provider.GetDefaultModeIndex(owner); if(i>=0) return i;} return _defaultModeIndex; }
    [Rva(0x9cb990)] public virtual bool SatisfySkillRangeIdModeIndex(int modeIndex) { return m_rangeIdModeIndex==modeIndex || (_extraRangeIdModeIndices!=null && Array.IndexOf(_extraRangeIdModeIndices,modeIndex)>=0); }
    [Rva(0x9c7ff0)] public virtual bool IsAvailable(PlayerSide operationSide) { return m_data.skillType != SkillType.PASSIVE && spEnough && ownerCanUseSkill && (_availableValidator == null || _availableValidator.Validate(m_owner)); }
    [Rva(0x9c87f0)] public bool IsTriggerable(PlayerSide operationSide, SkillTriggerReason triggerReason) { return ((IsAvailable(operationSide) && m_data.skillType == SkillType.MANUAL) || IsDiscardable() || chantSuspendable) && CanTriggerWithReason(triggerReason); }
    [Rva(0x9c7f20)] public bool IsAvailableForAutoTrigger(PlayerSide operationSide) { throw new NoImpl(0x9c7f20); }
    [Rva(0x9c7e60)] public bool IsAutoSkillTriggerable(PlayerSide operationSide) { throw new NoImpl(0x9c7e60); }
    [Rva(0x9c84a0)] public bool IsOpTriggerable(PlayerSide operationSide) { return m_owner.isMine ? IsClickable(operationSide) : IsTriggerable(operationSide, SkillTriggerReason.ManualOrReplay); }
    [Rva(0x9c8120)] public virtual bool IsClickable(PlayerSide side) { if(!IsTriggerable(side,SkillTriggerReason.ManualOrReplay) || isRemoteControlled || !m_owner.isMine)return false;if(isInChant && !chantSuspendable)return false;return BattleController.instance.gameMode.IsSkillClickable(); }
    [Rva(0x9c8270)] public bool IsOpRetriggerable(PlayerSide operationSide) { if(!IsRetriggerAvailable(operationSide))return false;if(!m_owner.isMine)return true;return !isRemoteControlled && m_owner.isMine && BattleController.instance.gameMode.IsSkillClickable(); }
    [Rva(0x9c8610)] public virtual bool IsRetriggerClickable(PlayerSide side) { throw new NoImpl(0x9c8610); }
    [Rva(0x9c85a0)] public virtual bool IsRetriggerAvailable(PlayerSide operationSide) { return false; }
    [Rva(0x9cf6d0)] public virtual bool isRetriggerable() { return false; }
    [Rva(0x9c8760)] public bool IsSuspendable() { throw new NoImpl(0x9c8760); }
    [Rva(0x9c3b10)] public virtual bool IsDiscardable() { return false; }
    [Rva(0x9c6d50)] public virtual bool CanTriggerWithReason(SkillTriggerReason triggerReason) { return true; }
    [Rva(0x9cbcd0)] public virtual bool TryForceToOverloadProgress() { throw new NoImpl(0x9cbcd0); }
    [Rva(0x9c5e10)] public virtual void AssignData(SkillData data, Character owner, Blackboard externalBlackboard, UnitDataFlowConfig.Delta modifier) { m_data=data;m_owner=owner;blackboard=externalBlackboard==null?data.blackboard:Blackboard.Union(m_data.blackboard,externalBlackboard);string range=data.rangeId??owner.defaultRangeId;float radius=blackboard==null?-1f:blackboard.GetFloatOrDefault("ability_range_radius",-1f,false);if(!modifier.IsNull()){if(modifier.blackboard!=null)blackboard=Blackboard.Union(blackboard,modifier.blackboard);if(!string.IsNullOrEmpty(modifier.rangeId))range=modifier.rangeId;}var signal=_GenerateSignalId(data);if(_writeDurationToAttackBlackboard && blackboard!=null){var duration=blackboard.GetFpOrDefault("duration",(FP)(-1),false);string k=string.Format("{0}{1}","attack@","duration");if(!blackboard.ContainsKey(k) && duration>FP.Zero)blackboard.Assign(k,duration);}m_ability.SetData(owner,new Ability.Options {blackboard=blackboard,signalId=signal,rangeId=range,rangeRadius=radius,familyGroup=familyGroup});m_ability.onCastStart=OnSkillStart;m_ability.onCastFinish=OnCastFinish;int n=_extraAbilities?.Length??0;for(int i=0;i<n;i++){var a=_extraAbilities[i];if(a!=null)a.SetData(owner,new Ability.Options {blackboard=blackboard,signalId=_attachSignalIds?string.Format("{0}.extra.{1}",signal,i):string.Empty,rangeId=range,rangeRadius=radius,familyGroup=familyGroup});}m_playCharWordWithPassiveType=_playCharWordWithPassiveType;m_waitForSkillEnd=false;m_maxTriggerTime=blackboard.GetIntOrDefault("skill_max_trigger_time",_maxTriggerTime,false);m_costMinSp=blackboard.GetIntOrDefault("skill_cost_min_sp",-1,false);blackboard.GenerateBlackboardWithPrefix(ref m_attackBlackboard,"attack@");if(_beginAnimValidator!=null)_beginAnimValidator.SetData(owner,blackboard,false);n=m_behaviours?.Length??0;for(int i=0;i<n;i++)m_behaviours[i].AssignData(blackboard);if(_availableValidator!=null)_availableValidator.SetData(owner,blackboard,false); }
    [Rva(0x9c6dc0)] public bool Cast(Ability.FinishCallbackDelegate finishCb, PlayerSide operationSide) { if(!IsAvailable(operationSide))return false;if(DoCast(finishCb,operationSide)){OnCastSucceed();return true;}int n=m_behaviours?.Length??0;for(int i=0;i<n;i++)m_behaviours[i].OnCastFailed();return false; }
    [Rva(0x9cbb30)] public void Tick(FP deltaTime) { if(m_owner==null) return; OnTick(deltaTime); int n=m_behaviours?.Length??0; for(int i=0;i<n;i++) m_behaviours[i].OnTick(deltaTime); }
    public abstract bool DoCast(Ability.FinishCallbackDelegate finishCb, PlayerSide operationSide);
    [Rva(0x9ca530)] public void OnSkillStart() { m_waitForSkillEnd=false;m_isOverloaded=false;m_owner.OnSkillStart();int n=m_behaviours?.Length??0;for(int i=0;i<n;i++)m_behaviours[i].OnSkillStart();if(_earlySkillFinishAtAttackFinished){m_isEarlyFinished=false;m_owner.eventPool.Once(Entity.Event.ON_ATTACK_FINISHED_EVENT,_OnReceiveAttackFinishEvent);}if(!hasSkillBeginAnim)BattleController.PlayAudioAtPos("ON_SKILL_START",_GenerateSignalId(m_data),m_owner.worldPosition,m_owner);BattleController.instance.logger.OnSkillTrig(m_owner.data); }
    [Rva(0x9c9fb0)] public virtual void OnSkillEnd() { m_waitForSkillEnd=false;m_isOverloaded=false;if(m_owner!=null){if(_earlySkillFinishAtAttackFinished)owner.eventPool.Remove(Entity.Event.ON_ATTACK_FINISHED_EVENT,_OnReceiveAttackFinishEvent);if(!m_isEarlyFinished){owner.OnSkillFinish();string key=_GenerateSignalId(data);BattleController.PlayAudioAtPos("ON_SKILL_FINISH",key,owner!=null?m_owner.worldPosition:Vector3.zero,owner);}}for(int i=0;i<m_beginEffects.Count;i++)if(m_beginEffects[i].isValid)m_beginEffects[i].Lock().FinishMe(false);m_beginEffects.Clear();int n=m_behaviours?.Length??0;for(int i=0;i<n;i++)m_behaviours[i].OnSkillEnd(); }
    public abstract bool UseSkill(PlayerSide operationSide);
    [Rva(0x9cb920)] public virtual bool RetriggerSkill(PlayerSide operationSide) { return false; }
    [Rva(0x9c7bc0)] public virtual void InterruptIfNot() { m_startSkill=null; m_ability.InterruptIfNot(); if (_stopAffectOnInterrupt) ability.StopAffect(); }
    [Rva(0x9c98f0)] public virtual void OnEnterSkillState() { m_ability.ResetCooldown(true); }
    [Rva(0x9cbf60)] public virtual void TryPrepare() { throw new NoImpl(0x9cbf60); }
    [Rva(0x9c6cf0)] public virtual bool CanCastCheckBeforeStart() { return true; }
    public T GetBehaviour<T>() where T : Behaviour { if(m_behaviours==null)return null;foreach(var behaviour in m_behaviours)if(behaviour is T value)return value;return null; }
    [Rva(0x9c99d0)] public virtual void OnInit() { m_registeredAsModifier=false;m_triggerCnt=0;m_isOverloaded=false;m_beginAnim=_beginAnim;m_rangeIdModeIndex=_rangeIdModeIndex;m_beginAnimDown=_beginAnimDown;int n=m_behaviours?.Length??0;for(int i=0;i<n;i++)m_behaviours[i].OnInit(); }
    [Rva(0x9c9150)] public virtual void OnBorn() { if (isUsedUp) registeredAsModifier=true; var unit=m_owner; if (_extraAbilities!=null) foreach(var a in _extraAbilities) if(a!=null) a.Attach(unit); if(m_behaviours!=null) foreach(var b in m_behaviours) b.OnBorn(); }
    [Rva(0x9c4330)] public virtual void OnLocate() { }
    [Rva(0x9c9b40)] public virtual void OnOverload() { throw new NoImpl(0x9c9b40); }
    [Rva(0x9c9c20)] public virtual void OnOwnerFinish(Entity.FinishReason reason) { InterruptIfNot();if(m_ability.isAttached)ability.Detach();if(m_waitForSkillEnd){m_waitForSkillEnd=false;string key=_GenerateSignalId(data);BattleController.PlayAudioAtPos("ON_SKILL_FINISH",key,owner!=null?m_owner.worldPosition:Vector3.zero,owner);}registeredAsModifier=false;for(int i=0;i<(m_behaviours?.Length??0);i++)m_behaviours[i].OnOwnerFinish(reason);m_owner=null; }
    [Rva(0x9c95b0)] public virtual void OnCastSucceed() { if(!_allowSpRecoveryWhenAffecting)registeredAsModifier=true;m_triggerCnt++;m_owner.sharedData.skillTriggerCnt++;if(isUsedUp){registeredAsModifier=true;if(m_owner!=null)m_owner.spController.MarkInvalid();}int n=m_behaviours?.Length??0;for(int i=0;i<n;i++)m_behaviours[i].OnCastSucceed();m_owner.OnSkillCastSucceed();if(BattleController.hasInstance)BattleController.instance.eventPool.Emit(BattleEvent.ON_SKILL_CASTED,this); }
    [Rva(0x9c93a0)] public virtual void OnCastFailedInSkillState() { for (int i = 0, n = m_behaviours?.Length ?? 0; i < n; i++) m_behaviours[i].OnCastFailed(); }
    [Rva(0x9c8bc0)] public virtual bool OnBeforeAttack(Ability ability, bool isCombat) { return true; }
    [Rva(0x9c8a60)] public virtual void OnAfterAttack(Ability ability, bool isCombat, Ability.FinishReason reason) { foreach(var b in m_behaviours) b.OnAfterAttack(ability,isCombat,reason); }
    [Rva(0x9c7ae0)] public bool GetValue(AttributeType attribute, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { throw new NoImpl(0x9c7ae0); }
    [Rva(0x9c78a0)] public Blackboard GetAttackBlackboard(UnitMode mode) { return _attackBlackboardModeIndex<0 || mode.index==_attackBlackboardModeIndex || (_extraAttackBlackboardModeIndices!=null && Array.IndexOf(_extraAttackBlackboardModeIndices,mode.index)>=0) ? m_attackBlackboard : null; }
    [Rva(0x9cb0b0)] public virtual void PlayBeginEffectAndAudio() { if(beginEffect!=null && beginEffect.Length>0){m_beginEffects.Clear();int n=beginEffect?.Length??0;for(int i=0;i<n;i++){Torappu.Battle.Effects.Effect e;if(!_useFaceVector)e=BattleController.instance.CreateEffect(beginEffect[i],owner,owner,1f);else{var dir=owner.faceVector;e=BattleController.instance.CreateEffect(beginEffect[i],owner,owner,new Vector3(dir.x,dir.y,0f),1f);}if(e!=null)m_beginEffects.Add(e);}}PlayBeginAudio(); }
    [Rva(0x9c7d00)] public void InterruptStartIfNot() { if (m_startSkillCoroutine.isValid) { BattleController.StopBattleCoroutine(owner,m_startSkillCoroutine); m_startSkillCoroutine.MarkInvalid(); } if (isInChant) m_chantBehavior.InterruptChantIfNot(); }
    [Rva(0x9c72c0)] public void DoStartSkill() { if(m_startSkill==null)return;m_startSkill();m_startSkill=null; }
    [Rva(0x9cadb0)] public virtual IEnumerator PlayBeginAnimation() { return new _PlayBeginAnimation_d__242(0) { __4__this = this }; }
    [Rva(0x9cae60)] public virtual void PlayBeginAudio() { BattleController.PlayAudioAtPos("ON_SKILL_START",_GenerateSignalId(m_data),m_owner.worldPosition,m_owner); }
    [Rva(0x9c8d30)] public virtual void OnBeforeSkillBeginAnim() { }
    [Rva(0x9c8d90)] public void OnBeforeSkillStart(System.Action startSkill) { m_startSkill=startSkill;if(hasPlayedBeginAnim)return;OnBeforeSkillBeginAnim();if(hasSkillBeginAnim && IsAvailable(PlayerSide.DEFAULT) && CanCastCheckBeforeStart()){foreach(var b in m_behaviours)b.OnBeforePlayBeginAnim();if(_earlyVoice && BattleController.hasInstance)BattleController.instance.eventPool.Emit(BattleEvent.ON_SKILL_BEGIN_BEFORE_START,this);PlayBeginEffectAndAudio();m_startSkillCoroutine=BattleController.StartBattleCoroutine(owner,hasChant?m_chantBehavior.StartChant():PlayBeginAnimation());return;}startSkill(); }
    [Rva(0x9c8c50)] public void OnBeforePlayBeginAnimation() { throw new NoImpl(0x9c8c50); }
    [Rva(0x9c6f90)] public void ClearBeginEffect() { throw new NoImpl(0x9c6f90); }
    [Rva(0x9c71c0)] public void DealDummySkillBehaviours(Deck deck, Deck.Card card) { throw new NoImpl(0x9c71c0); }
    [Rva(0x9c7590)] public virtual void GatherEffects(List<string> effects) { throw new NoImpl(0x9c7590); }
    [Rva(0x9c7790)] public virtual void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x9c7790); }
    [Rva(0x9c7480)] public virtual void GatherBuffs(List<BuffData> buffs) { throw new NoImpl(0x9c7480); }
    [Rva(0x9c7360)] public virtual void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> actions) { throw new NoImpl(0x9c7360); }
    [Rva(0x9caa30)] public virtual void OnTick(FP deltaTime) { if (!m_owner.alive) return; UpdateSpRecovery(); if (m_waitForSkillEnd && !isAffecting) OnSkillEnd(); if (_canSilenced && isAffecting && m_owner.isValid && m_owner.isSilenced) InterruptIfNot(); if (MathUtil.GT(remainingOverloadProgress,FP.Zero) && isAffecting && !m_isOverloaded) {m_isOverloaded=true;m_ability.OnOverload();} }
    [Rva(0x9cabc0)] public void OverloadIfNecessary() { if (MathUtil.GT(remainingOverloadProgress,FP.Zero) && isAffecting && !m_isOverloaded) {m_isOverloaded=true;m_ability.OnOverload();} }
    [Rva(0x9cb600)] public bool ReduceSp(int delta) { if(delta==0 || canCastWithNoSp || canSkipReduceSp) return true; var m=Modifier.NewSp((FP)(-delta),m_owner,m_owner); return m_owner.ApplyModifier(ref m,false); }
    [Rva(0x9cc040)] public virtual void UpdateSpRecovery() { if(!recoverSpWhenAffecting && !isUsedUp)registeredAsModifier=isAffecting; }
    [Rva(0x9c94c0)] public virtual void OnCastFinish(Ability ability, Ability.FinishReason reason, bool resetCd) { if (!isAffecting) OnSkillEnd(); else m_waitForSkillEnd=true; }
    [Rva(0x9c6ac0)] public virtual void Awake() { m_rangeIdModeIndex=_rangeIdModeIndex;m_ability=GetComponent<Ability>();m_behaviours=GetComponents<Behaviour>();for(int i=0,n=m_behaviours.Length;i<n;i++)m_behaviours[i].skill=this;m_chantBehavior=GetComponent<Torappu.Battle.Skills.ChantBeforeSkill>(); }
    [Rva(0x9cc240)] public string _GenerateSignalId(SkillData data) { return data.isPrefabKeyOverridden && !string.IsNullOrEmpty(data.prefabKey) ? data.prefabKey : data.skillId; }
    [Rva(0x9cc450)] public void _OnReceiveAttackFinishEvent(object arg) { if(m_isEarlyFinished || owner==null)return;m_isEarlyFinished=true;owner.OnSkillFinish();BattleController.PlayAudioAtPos("ON_SKILL_FINISH",_GenerateSignalId(data),owner!=null?owner.worldPosition:Vector3.zero,owner); }
    [Rva(0x9cc130)] public void _ApplyModifierToData(UnitDataFlowConfig.Delta modifier, ref string rangeId) { throw new NoImpl(0x9cc130); }
    [Rva(0x9cb4c0)] public void PostprocessData(Dictionary<string, TalentData> talentMap) { if (m_behaviours!=null) foreach(var b in m_behaviours) b.PostprocessData(talentMap); }
    [Rva(0x9cbac0)] public void SwitchSkillRangeIdModeIndex(int modeIndex) { m_rangeIdModeIndex = modeIndex; }
    [Rva(0x9cba60)] public void SwitchSkillCharWordToPassiveType() { throw new NoImpl(0x9cba60); }
    [Rva(0x9c89f0)] public void ModifyCostMinSp(int sp) { m_costMinSp = sp; }
    [Rva(0x9c8980)] public void ModifyCastWithNoSp(bool castWithNoSp) { m_castWithNoSp = castWithNoSp; }
    [Rva(0x9cc2e0)] public bool _IsStackable() { throw new NoImpl(0x9cc2e0); }
    [Rva(0x9cb850)] public void ReplaceBeginAnim(string beginAnim, string beginAnimDown) { throw new NoImpl(0x9cb850); }
    [Rva(0x9c7130)] public void ClearReplaceBeginAnim() { throw new NoImpl(0x9c7130); }
    [Rva(0x9cc6b0)] public BasicSkill() { throw new NoImpl(0x9cc6b0); }

    public abstract partial class Behaviour : MonoBehaviour
    {
        public BasicSkill skill { get; set; }
        public Character owner
        {
            [Rva(0x9d0290)] get { return skill.owner; }
        }
        public Blackboard blackboard
        {
            [Rva(0x9d00b0)] get { return skill.blackboard; }
        }
        public SkillData data
        {
            [Rva(0x9d01a0)] get { throw new NoImpl(0x9d01a0); }
        }
        [Rva(0x9cfb50)] public virtual void Init(BasicSkill skill) { this.skill = skill; }
        [Rva(0x9cf8f0)] public virtual void AssignData(Blackboard blackboard) { }
        [Rva(0x9cfdb0)] public virtual void OnCastSucceed() { }
        [Rva(0x9cfd50)] public virtual void OnCastFailed() { }
        [Rva(0x9cf9d0)] public bool DoCastSkill(Ability.FinishCallbackDelegate finishCb, PlayerSide operationSide) { throw new NoImpl(0x9cf9d0); }
        [Rva(0x9cfff0)] public virtual void PostprocessData(Dictionary<string, TalentData> talentMap) { }
        [Rva(0x9cff30)] public virtual void OnSkillStart() { }
        [Rva(0x9cfed0)] public virtual void OnSkillEnd() { }
        [Rva(0x9cfe10)] public virtual void OnInit() { }
        [Rva(0x9cfe70)] public virtual void OnOwnerFinish(Entity.FinishReason reason) { }
        [Rva(0x9cfcf0)] public virtual void OnBorn() { }
        [Rva(0x9cf950)] public virtual void DealAttachInDummy(Deck deck, Deck.Card card) { }
        [Rva(0x9cff90)] public virtual void OnTick(FP deltaTime) { }
        [Rva(0x9cfc90)] public virtual void OnBeforePlayBeginAnim() { }
        [Rva(0x9cfc00)] public virtual void OnAfterAttack(Ability ability, bool isCombat, Ability.FinishReason reason) {  }
        [Rva(0x9d0050)] public Behaviour() { throw new NoImpl(0x9d0050); }
    }

    public sealed partial class _PlayBeginAnimation_d__242 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public BasicSkill __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _PlayBeginAnimation_d__242(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x9dc9a0)] public bool MoveNext() { var s=__4__this;if(__1__state==0){__1__state=-1;if(s._forceAnimFaceToDefault)s.owner.FaceToDirection(true,false);var t=s.m_owner.PlayAnimation(s.beginAnim,false,1f,false);if(MathUtil.GT(t,0f)){__2__current=AsyncUtil.WaitForFixedSeconds(t);__1__state=1;return true;}}else if(__1__state==1)__1__state=-1;else return false;s.DoStartSkill();return false; }
        [Rva(0x9dcb70)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _PlayBeginAnimation_d__242() { } // Placeholder: for subclasses and for loading snapshots
    }
}
