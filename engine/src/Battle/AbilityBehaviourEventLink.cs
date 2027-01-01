using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AbilityBehaviourEventLink : AbilityStandard.Behaviour
{
    public List<AbilityStandard.Event> _eventToLink;
    public List<AbilityStandard.Behaviour> _behavioursToLink;

    [Rva(0x61c6d0)] public override void OnEvent(AbilityStandard.Event ev) {
        if (_behavioursToLink == null || _eventToLink == null || !_eventToLink.Contains(ev)) return;
        foreach (var behaviour in _behavioursToLink)
            if (behaviour != null) behaviour.OnEvent(ev);
    }
    [Rva(0x61c8b0)] public AbilityBehaviourEventLink() { throw new NoImpl(0x61c8b0); }
}
