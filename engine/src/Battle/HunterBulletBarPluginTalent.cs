using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class HunterBulletBarPluginTalent : UIPluginTalent
{
    public Character m_characterOwner;
    public Ability m_traitAbility;

    public override PluginType type
    {
        [Rva(0x9fe490)] get { return PluginType.UNIT_HUD; }
    }
    public Character characterOwner
    {
        [Rva(0x9fdc90)] get { if (m_characterOwner == null) m_characterOwner = owner as Character; return m_characterOwner; }
    }
    public Ability traitAbiliy
    {
        [Rva(0x9fe370)] get { if (m_traitAbility != null) return m_traitAbility; if (characterOwner == null) return null; m_traitAbility = characterOwner.traitOrTraitAsTalentAbility; return m_traitAbility; }
    }
    public bool needDisplay
    {
        [Rva(0x9fe110)] [Visual] get { return default; }
    }
    public int currentCnt
    {
        [Rva(0x9fde30)] [Visual] get { return default; }
    }
    public int maxCnt
    {
        [Rva(0x9fdfa0)] [Visual] get { return default; }
    }
    [Rva(0x9fdab0)] [Visual] public override UnitTalentUIPlugin LoadPlugin(string pluginName) { return default; }
    [Rva(0x9fd8b0)] public override void DoAttach() { base.DoAttach(); owner.eventPool.On(Entity.Event.ON_HUD_CREATED, _OnHudCreated); }
    [Rva(0x9fd9b0)] public override void DoDetach() { base.DoDetach(); owner.eventPool.Remove(Entity.Event.ON_HUD_CREATED, _OnHudCreated); }
    [Rva(0x9fdbb0)] [Visual] public void _OnHudCreated(object arg) {  }
    [Rva(0x9fdc30)] public HunterBulletBarPluginTalent() {  }
}
