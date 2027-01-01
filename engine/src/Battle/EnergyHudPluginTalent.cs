using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class EnergyHudPluginTalent : UIPluginTalent
{
    public Torappu.Battle.Abilities.EnergyBuffAbility _energyBuffAbility;

    public Torappu.Battle.Abilities.EnergyBuffAbility energyBuffAbility
    {
        [Rva(0x9fc010)] get { return _energyBuffAbility; }
    }
    public override PluginType type
    {
        [Rva(0x9fc070)] get { return PluginType.UNIT_HUD; }
    }
    [Rva(0x9fbb00)] public override void DoAttach() { base.DoAttach(); _energyBuffAbility = ability as Torappu.Battle.Abilities.EnergyBuffAbility; owner.eventPool.On(Entity.Event.ON_HUD_CREATED, _OnHudCreated); }
    [Rva(0x9fbcf0)] public override void DoDetach() { base.DoDetach(); owner.eventPool.Remove(Entity.Event.ON_HUD_CREATED, _OnHudCreated); }
    [Rva(0x9fbf30)] public void _OnHudCreated(object arg) { CreatePlugin(); AttachPluginToUI(); }
    [Rva(0x9fbe30)] [Visual] public override UnitTalentUIPlugin LoadPlugin(string pluginName) { return default; }
    [Rva(0x9fbfb0)] public EnergyHudPluginTalent() { throw new NoImpl(0x9fbfb0); }
}
