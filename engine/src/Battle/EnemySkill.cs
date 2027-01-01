using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class EnemySkill : MonoBehaviour, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>, IEffectSource
{
    public Ability.FamilyGroupMask _familyMask;
    public TargetTrigger _trigger;
    public bool _checkParentActive;
    public int _maxTriggerTime;
    public bool _resetMainAbilityCdWhenCastEnd;
    public bool _resetCdWaitFirstPeriod;
    public int _overwriteInitCooldown;
    public bool _ignoreSilence;
    public bool _immuneStunWhenAffecting;
    public bool _addEnemyIdToSignalId;
    public bool _castLikeAttack;
    public int m_spCost;
    public int m_triggerCnt;
    public PeriodicTimer m_cooldownTimer;
    public Ability.FinishCallbackDelegate m_finishCb;
    public Ability m_mainAbility;
    public bool m_registeredAsModifier;
    public Behaviour[] m_behaviours;

    public bool isEnabled
    {
        [Rva(0x7318c0)] get { return _checkParentActive?gameObject.activeInHierarchy:gameObject.activeSelf; }
        [Rva(0x732070)] set { SetEnabledInternal(value,false); }
    }
    public virtual string skillKey
    {
        [Rva(0x731eb0)] get { return name; }
    }
    public float initialCooldown
    {
        [Rva(0x731810)] get { throw new NoImpl(0x731810); }
    }
    public int priority
    {
        [Rva(0x731ce0)] get { return data.priority; }
    }
    public Ability ability { get; set; }
    public TargetTrigger trigger
    {
        [Rva(0x731f10)] get { return _trigger; }
    }
    public PeriodicTimer cooldownTimer
    {
        [Rva(0x731690)] get { return m_cooldownTimer; }
    }
    public bool isUsedUp
    {
        [Rva(0x731a80)] get { return _maxTriggerTime>=0 && _maxTriggerTime<=m_triggerCnt; }
    }
    public bool resetMainAbilityCdWhenCastEnd
    {
        [Rva(0x731e50)] get { return _resetMainAbilityCdWhenCastEnd; }
    }
    public UnitMode parentMode { get; set; }
    public bool isRoot
    {
        [Rva(0x731950)] get { return parentMode==null; }
    }
    public LevelData.EnemyData.ESkillData data { get; set; }
    public Enemy owner { get; set; }
    public virtual bool recoverSpWhenAffecting
    {
        [Rva(0x731d90)] get { return false; }
    }
    public virtual bool immuneStunWhenAffecting
    {
        [Rva(0x7317b0)] get { return _immuneStunWhenAffecting; }
    }
    public bool ownerSkillActivatable
    {
        [Rva(0x731af0)] get { return !owner.attributes.GetAbnormalFlag((AbnormalFlag)0x18); }
    }
    public bool registeredAsModifier
    {
        [Rva(0x731df0)] get { return m_registeredAsModifier; }
        [Rva(0x7321f0)] set { _UpdateRegisterAsModifier(value,false); }
    }
    public bool isSpCostSkill
    {
        [Rva(0x731a20)] get { return m_spCost>0; }
    }
    public Ability.FamilyGroup familyGroup
    {
        [Rva(0x731750)] get { return _castLikeAttack?(Ability.FamilyGroup)0:(Ability.FamilyGroup)2; }
    }
    public long attributeMask
    {
        [Rva(0x731630)] get { return 0; }
    }
    public long abnormalFlagMask
    {
        [Rva(0x7314d0)] get { return 2; }
    }
    public long abnormalImmuneMask
    {
        [Rva(0x731580)] get { return _immuneStunWhenAffecting?1:0; }
    }
    public long abnormalAntiMask
    {
        [Rva(0x7313b0)] get { return 0; }
    }
    public long abnormalComboMask
    {
        [Rva(0x731470)] get { return 0; }
    }
    public long abnormalComboImmuneMask
    {
        [Rva(0x731410)] get { return 0; }
    }
    [Rva(0x730140)] public bool GetValue(AttributeType attribute, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { addition=multiplier=finalAddition=finalScaler=(FP)0;return false; }
    [Rva(0x72ea80)] public virtual void AssignData(LevelData.EnemyData.ESkillData data, Enemy owner) { this.data=data;this.owner=owner;m_spCost=data.spCost;ability.SetData(owner,new Ability.Options{blackboard=data.blackboard,signalId=_addEnemyIdToSignalId?string.Format("{0}.{1}",owner.id,name):name,rangeId=null,rangeRadius=_GetRangeRadius(data,owner),familyGroup=familyGroup});ability.onCastStart=new System.Action(_OnCastStart);
if(_trigger!=null && data.blackboard!=null)_trigger.SetData(data.blackboard);SetEnabledInternal(true,true);for(int i=0,n=CollectionExtensions.SafeCount(m_behaviours);i<n;i++)m_behaviours[i].AssignData(ability.blackboard); }
    [Rva(0x730220)] public void Init() { if(_trigger!=null)_trigger.Reset(owner,ability);m_triggerCnt=0;m_cooldownTimer.Reset((FP)(_overwriteInitCooldown<0?data.initCooldown:(float)_overwriteInitCooldown),true);_UpdateRegisterAsModifier(false,true); }
    [Rva(0x72f0a0)] public void Attach() { if(SetEnabledInternal(true,false))for(int i=0,n=CollectionExtensions.SafeCount(m_behaviours);i<n;i++)m_behaviours[i].OnAttach();if(!ability.isAttached)ability.Attach(owner); }
    [Rva(0x72fe50)] public void Detach() { if(ability.isAttached)ability.Detach();if(SetEnabledInternal(false,false))for(int i=0,n=CollectionExtensions.SafeCount(m_behaviours);i<n;i++)m_behaviours[i].OnDetach(); }
    [Rva(0x72f510)] public bool CastToTarget(Entity target, Ability mainAbility, Ability.FinishCallbackDelegate finishCb, bool firstAttack) { m_finishCb=finishCb;m_mainAbility=mainAbility;if(ability.gameObject.activeInHierarchy && TryReduceSp(m_spCost) && ability.CastToTarget(target,_OnCastFinish,firstAttack)){m_cooldownTimer.Next();ResetSkillCooldownIfNeeded();m_triggerCnt++;OnCastSucceed();return true;}m_finishCb=null;m_mainAbility=null;return false; }
    [Rva(0x72e600)] public virtual void ResetSkillCooldownIfNeeded() { if(m_triggerCnt!=0)return;m_cooldownTimer.Reset((FP)data.cooldown,true); }
    [Rva(0x72fc70)] public bool CheckFamilyMask(Ability.FamilyGroup familyGroup) { return Misc.IndexBelongToBinaryMask((int)familyGroup,(int)_familyMask); }
    [Rva(0x730750)] public void SetParentMode(UnitMode parentMode) { this.parentMode = parentMode; }
    [Rva(0x72fcf0)] public virtual bool CheckTrigger(bool allowNoTrigger, bool forceRefresh) { if(!CheckAvailable())return false;if(allowNoTrigger && _trigger==null)return true;return _trigger!=null && _trigger.Search(forceRefresh); }
    [Rva(0x72f970)] public virtual bool CheckAvailable() { return isEnabled && m_cooldownTimer.isReady && ability.isReady && !isUsedUp && (_ignoreSilence || !owner.isSilencedOrStunned) && ownerSkillActivatable && (FP)m_spCost<=owner.sp; }
    [Rva(0x730030)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x730030); }
    [Rva(0x730800)] public void Tick(FP deltaTime) { if(owner==null)return;OnTick(deltaTime);for(int i=0,n=CollectionExtensions.SafeCount(m_behaviours);i<n;i++)m_behaviours[i].OnTick(deltaTime); }
    [Rva(0x730520)] public virtual void OnTick(FP deltaTime) { if(ability.isCasting)return;m_cooldownTimer.Update(deltaTime*owner.slowDown); }
    [Rva(0x7304c0)] public void OnCastSucceed() { registeredAsModifier=true; }
    [Rva(0x730680)] public bool SetEnabledInternal(bool value, bool force) { if(!force && value==isEnabled)return false;GameObjectUtil.SetActiveIfNecessary(gameObject,value);return true; }
    [Rva(0x730ae0)] public bool TryReduceSp(int spCost) { if(spCost<1)return true;var m=Modifier.NewSp((FP)(-spCost),owner,owner);return owner.ApplyModifier(ref m,false); }
    [Rva(0x730d00)] public static float _GetRangeRadius(LevelData.EnemyData.ESkillData data, Enemy owner) { float r=owner.GetModeRangeRadius(null);return data.blackboard==null?r:data.blackboard.GetFloatOrDefault("range_radius",r,false); }
    [Rva(0x731010)] public void _OnCastStart() { for(int i=0,n=CollectionExtensions.SafeCount(m_behaviours);i<n;i++)m_behaviours[i].OnCastStart(); }
    [Rva(0x730de0)] public void _OnCastFinish(Ability ability, Ability.FinishReason reason, bool firstAttack) { m_cooldownTimer.Reset(true);if(m_mainAbility!=null && _resetMainAbilityCdWhenCastEnd)m_mainAbility.ResetCooldown(_resetCdWaitFirstPeriod);m_mainAbility=null;if(m_finishCb!=null){m_finishCb(ability,reason,firstAttack);m_finishCb=null;}registeredAsModifier=false;for(int i=0,n=CollectionExtensions.SafeCount(m_behaviours);i<n;i++)m_behaviours[i].OnCastFinish(reason); }
    [Rva(0x731130)] public void _UpdateRegisterAsModifier(bool value, bool force) { if(!force && m_registeredAsModifier==value)return;m_registeredAsModifier=value;if(value)owner.attributes.AddModifier(this);else owner.attributes.RemoveModifier(this); }
    [Rva(0x72f2e0)] public void Awake() { ability=GetComponent<Ability>();m_behaviours=GetComponents<Behaviour>();for(int i=0,n=m_behaviours.Length;i<n;i++)m_behaviours[i].skill=this; }
    [Rva(0x731290)] public EnemySkill() { throw new NoImpl(0x731290); }

    public partial class Behaviour : MonoBehaviour
    {
        public EnemySkill skill { get; set; }
        public Enemy owner
        {
            [Rva(0x72e1e0)] get { return skill.owner; }
        }
        public LevelData.EnemyData.ESkillData data
        {
            [Rva(0x72e100)] get { return skill.data; }
        }
        public Ability ability
        {
            [Rva(0x72e020)] get { return skill.ability; }
        }
        [Rva(0x72dd30)] public virtual void Init(EnemySkill skill) { this.skill = skill; }
        [Rva(0x72dcd0)] public virtual void AssignData(Blackboard blackboard) { }
        [Rva(0x72dde0)] public virtual void OnAttach() { }
        [Rva(0x72df00)] public virtual void OnDetach() { }
        [Rva(0x72df60)] public virtual void OnTick(FP deltaTime) { }
        [Rva(0x72dea0)] public virtual void OnCastStart() { }
        [Rva(0x72de40)] public virtual void OnCastFinish(Ability.FinishReason reason) { }
        [Rva(0x72dfc0)] public Behaviour() { throw new NoImpl(0x72dfc0); }
    }
}
