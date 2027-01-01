using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class PassiveAttachmentAbility : PassiveBuffAbility
{
    public BuffData[] _additiveActiveBuffs;
    public FamilyGroupMask _targetFamilyMask;
    public TargetValidator _targetValidator;
    public string _probKey;
    public AbilityAttachment m_attachment;

    public override bool isAffecting
    {
        [Rva(0xff4550)] get { return isAttached; }
    }
    [Rva(0xff43f0)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xff43f0); }
    [Rva(0xff42b0)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);if(_targetValidator!=null)_targetValidator.SetData(owner,blackboard,false);m_attachment.m_targetValidator=_targetValidator; }
    [Rva(0xff4060)] public override void DoAttach(Entity owner) { base.DoAttach(owner);m_attachment.activeBuffData=_additiveActiveBuffs;m_attachment.source=owner;m_attachment.extraBlackboard=blackboard;if(!string.IsNullOrEmpty(_probKey))m_attachment.prob=blackboard.GetFloatOrDefault(_probKey,-1f,false);owner.RegisterAbilityAttachment(m_attachment,(int)_targetFamilyMask); }
    [Rva(0xff41d0)] public override void DoDetach() { if(owner!=null)owner.UnregisterAbilityAttachment(m_attachment,(int)_targetFamilyMask);base.DoDetach(); }
    [Rva(0xff44a0)] public PassiveAttachmentAbility() { throw new NoImpl(0xff44a0); }
}
