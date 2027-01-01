using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class FootBallHudPluginTalent : UIPluginTalent
{
    public Torappu.Battle.UI.FootBallHudPlugin m_hudPlugin;
    public FootballEnemy m_footballEnemy;
    public FP m_maxValue;
    public FP m_currentValue;
    public FP m_forceVectorX;
    public FP m_forceVectorY;
    public FP m_frictionFactor;
    public FP m_force;

    public override PluginType type
    {
        [Rva(0x9fd370)] get { throw new NoImpl(0x9fd370); }
    }
    [Rva(0x9fc0d0)] public override void AssignData(TalentData data, Unit owner, UnitDataFlowConfig.Delta modifier) { throw new NoImpl(0x9fc0d0); }
    [Rva(0x9fc360)] public override void DoAttach() { throw new NoImpl(0x9fc360); }
    [Rva(0x9fc460)] public override void DoDetach() { throw new NoImpl(0x9fc460); }
    [Rva(0x9fd190)] public void _OnHudCreated(object arg) { throw new NoImpl(0x9fd190); }
    [Rva(0x9fc590)] public override UnitTalentUIPlugin LoadPlugin(string pluginName) { throw new NoImpl(0x9fc590); }
    [Rva(0x9fce80)] public void Reset(bool resetPlugin) { throw new NoImpl(0x9fce80); }
    [Rva(0x9fcb10)] public void OnTakeDamage(Entity source, FP directionX, FP directionY, FP value) { throw new NoImpl(0x9fcb10); }
    [Rva(0x9fc930)] public void OnTakeDamageNotKnock(Entity source, FP directionX, FP directionY, FP value) { throw new NoImpl(0x9fc930); }
    [Rva(0x9fcf90)] public void TryKnockBack() { throw new NoImpl(0x9fcf90); }
    [Rva(0x9fc880)] public void OnKnockBack() { throw new NoImpl(0x9fc880); }
    [Rva(0x9fc780)] public void OnKickByEnemy(Vector2 direction, FP forceScale) { throw new NoImpl(0x9fc780); }
    [Rva(0x9fc690)] public void ModifyKickValue(FP value) { throw new NoImpl(0x9fc690); }
    [Rva(0x9fd310)] public FootBallHudPluginTalent() { throw new NoImpl(0x9fd310); }
}
