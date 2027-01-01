using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MultiAppearSkill : AppearSkill
{
    public bool m_pendingToCast;

    [Rva(0x9ebdc0)] public override bool IsAvailable(PlayerSide operationSide) { return base.IsAvailable(operationSide)||m_pendingToCast; }
    [Rva(0x9ebec0)] public override void OnTick(FP deltaTime)
    {
        base.OnTick(deltaTime);
        if(owner.alive && m_pendingToCast && ownerCanUseSkill)
        {
            ability.StopAffect();
            OnSkillEnd();
            if(UseSkill(PlayerSide.DEFAULT)) m_pendingToCast=false;
            else DLog.LogError("[Skill] [Texas2] Not expected situation here.");
        }
    }
    [Rva(0x9ec0b0)] public void SetPendingToCast() { throw new NoImpl(0x9ec0b0); }
    [Rva(0x9ebe50)] public override void OnBorn() { base.OnBorn();m_pendingToCast=false; }
    [Rva(0x9ec130)] public void _StopSkill() { throw new NoImpl(0x9ec130); }
    [Rva(0x9ec200)] public MultiAppearSkill() { throw new NoImpl(0x9ec200); }
}
