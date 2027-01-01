using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CastSkillWithCost : CastSkill, Torappu.Battle.UI.IHudPluginSource
{
    public int m_requiredCost;

    public int requiredCost
    {
        [Rva(0x9e06b0)] get { return m_requiredCost; }
        [Rva(0x9e0710)] set { m_requiredCost = value; }
    }
    [Rva(0x9e0380)] public override bool IsAvailable(PlayerSide operationSide) { throw new NoImpl(0x9e0380); }
    [Rva(0x9e0440)] public override void OnInit() { throw new NoImpl(0x9e0440); }
    [Rva(0x9dff80)] public override bool DoCast(Ability.FinishCallbackDelegate finishCb, PlayerSide operationSide) { throw new NoImpl(0x9dff80); }
    [Rva(0x9e0540)] public virtual bool ReduceCost(int cost, PlayerSide operationSide) { throw new NoImpl(0x9e0540); }
    [Rva(0x9e0260)] public void GatherHudPluginTypes(List<string> pluginNames) { throw new NoImpl(0x9e0260); }
    [Rva(0x9e0630)] public CastSkillWithCost() { throw new NoImpl(0x9e0630); }
}
