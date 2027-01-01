using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AppearTalent : Torappu.Battle.Talent
{
    public bool _castOnLocate;

    [Rva(0x9dd2b0)] public override void DoAttach() { base.DoAttach(); owner.eventPool.On(Entity.Event.ON_LOCATE, _OnLocate); owner.eventPool.On(Entity.Event.ON_BORN, _OnBorn); }
    [Rva(0x9dd4a0)] public override void DoDetach() { base.DoDetach(); owner.eventPool.Remove(Entity.Event.ON_LOCATE, _OnLocate); owner.eventPool.Remove(Entity.Event.ON_BORN, _OnBorn); }
    [Rva(0x9dd690)] public void _OnBorn(object arg) { if (_castOnLocate) return; m_ability.CastDirectly(null, true); }
    [Rva(0x9dd790)] public void _OnLocate(object arg) { if (!_castOnLocate) return; m_ability.CastDirectly(null, true); }
    [Rva(0x9dd890)] public AppearTalent() { throw new NoImpl(0x9dd890); }
}
