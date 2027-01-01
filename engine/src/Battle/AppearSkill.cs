using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AppearSkill : BasicSkill, IEffectSource
{
    public string _overrideStartEffect;
    public bool _switchToState;
    public bool _castOnLocate;
    public bool _overrideAudioSignalId;
    public bool m_available;

    public string overrideStartEffect
    {
        [Rva(0x9c4560)] get { return _overrideStartEffect; }
    }
    public override bool overrideAudioSignalId
    {
        [Rva(0x9c4500)] get { return _overrideAudioSignalId; }
    }
    [Rva(0x9c3fd0)] public override bool IsAvailable(PlayerSide operationSide) { return m_available; }
    [Rva(0x9c4100)] public override void OnInit() { base.OnInit();m_available=true;if(!m_ability.isAttached)ability.Attach(owner); }
    [Rva(0x9c3de0)] public override bool DoCast(Ability.FinishCallbackDelegate finishCb, PlayerSide operationSide) { if(!m_ability.CastDirectly(finishCb,true))return false;m_available=false;return true; }
    [Rva(0x9c43f0)] public override bool UseSkill(PlayerSide operationSide) { if(_switchToState){owner.SwitchToSkillState();return true;}return Cast(null,operationSide); }
    [Rva(0x9c4040)] public override void OnBorn() { base.OnBorn();if(!_castOnLocate)UseSkill(owner.playerSide); }
    [Rva(0x9c4200)] public override void OnLocate() { if(_castOnLocate)UseSkill(owner.playerSide); }
    [Rva(0x9c3f10)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0x9c3f10); }
    [Rva(0x9c44a0)] public AppearSkill() { throw new NoImpl(0x9c44a0); }
}
