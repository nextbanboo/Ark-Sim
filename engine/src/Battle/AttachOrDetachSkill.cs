using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AttachOrDetachSkill : BasicSkill
{
    public bool _switchToState;
    public bool _isInfinity;
    public Ability[] m_abilities;
    public FP m_duration;
    public FP m_remainingTime;

    public override bool isAffecting
    {
        [Rva(0x9c57c0)] get { return m_ability.isAttached; }
    }
    public override FP remainingTime
    {
        [Rva(0x9c5970)] get { throw new NoImpl(0x9c5970); }
    }
    public override FP remainingProgress
    {
        [Rva(0x9c5870)] get { throw new NoImpl(0x9c5870); }
    }
    [Rva(0x9c4c60)] public override bool IsAvailable(PlayerSide operationSide) { return !isUsedUp && !ability.isAttached && base.IsAvailable(operationSide); }
    [Rva(0x9c4f30)] public override void OnInit() { base.OnInit();foreach(var a in m_abilities)if(a.selector!=null)a.selector.Reset(owner,ability,null); }
    [Rva(0x9c5100)] public override void OnOwnerFinish(Entity.FinishReason reason) { if (isAffecting) _DetachSkill(); base.OnOwnerFinish(reason); }
    [Rva(0x9c45c0)] public override void AssignData(SkillData data, Character owner, Blackboard externalBlackboard, UnitDataFlowConfig.Delta modifier) { base.AssignData(data,owner,externalBlackboard,modifier);foreach(var a in m_abilities)if(a!=m_ability)a.SetData(owner,new Ability.Options{blackboard=blackboard,signalId=data.skillId,rangeId=data.rangeId??owner.defaultRangeId,rangeRadius=-1f,familyGroup=(Ability.FamilyGroup)2}); }
    [Rva(0x9c4910)] public override bool DoCast(Ability.FinishCallbackDelegate finishCb, PlayerSide operationSide) { if(!ReduceSp(m_data.spCost))return false;foreach(var a in m_abilities)a.Attach(m_owner);m_duration=_isInfinity?Consts.INFINITY_TIME:blackboard.GetFpOrDefault("duration",FP.Zero,true);m_remainingTime=m_duration;OnSkillStart();finishCb?.Invoke(m_ability,(Ability.FinishReason)0,false);return true; }
    [Rva(0x9c4d10)] public override void OnCastSucceed() { base.OnCastSucceed();BattleController.PlayAudioAtPos("ON_ABILITY_START",m_ability.signalId,m_owner!=null?m_owner.worldPosition:Vector3.zero,m_owner); }
    [Rva(0x9c5550)] public override bool UseSkill(PlayerSide operationSide) { if(_switchToState){owner.SwitchToSkillState();return true;}return Cast(null,operationSide); }
    [Rva(0x9c51b0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(!m_owner.alive)return;if(!isAffecting){if(data.skillType==SkillType.AUTO && IsAvailable(PlayerSide.DEFAULT))UseSkill(owner.playerSide);}else{m_remainingTime-=deltaTime;if(m_remainingTime<=FP.Zero)_DetachSkill();} }
    [Rva(0x9c4880)] public override void Awake() { base.Awake();m_abilities=GetComponents<Ability>(); }
    [Rva(0x9c5600)] public void _DetachSkill() { foreach(var a in m_abilities)a.Detach();m_remainingTime=FP.Zero;UpdateSpRecovery();OnSkillEnd(); }
    [Rva(0x9c5760)] public AttachOrDetachSkill() { throw new NoImpl(0x9c5760); }
}
