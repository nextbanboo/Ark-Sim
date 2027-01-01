using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class BehaviourLink : Torappu.Battle.AbilityStandard.Behaviour
{
    public Torappu.Battle.AbilityStandard.Behaviour _linkedBehaviour;

    [Rva(0x1081d30)] public override void OnEvent(Torappu.Battle.AbilityStandard.Event ev) { base.OnEvent(ev); if (_linkedBehaviour != null) _linkedBehaviour.OnEvent(ev); }
    [Rva(0x1081e20)] public BehaviourLink() { throw new NoImpl(0x1081e20); }
}
