using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ToggleablePassiveAbilityGroup : ToggleablePassiveBuffAbility
{
    public Ability[] _abilities;

    [Rva(0xffb540)] public override void DoSetData(Entity owner, Options options) {
        base.DoSetData(owner, options);
        for (int i = 0; i < _abilities.Length; i++)
        {
            var child = options;
            child.signalId = string.Format("{0}.{1}", options.signalId, i + 1);
            _abilities[i].SetData(owner, child);
        }
    }
    [Rva(0xffb720)] public override void OnToggleChanged(bool isToggled) {
        for (int i = 0; i < _abilities.Length; i++)
        {
            if (isToggled) _abilities[i].Attach(owner);
            else _abilities[i].Detach();
        }
    }
    [Rva(0xffb880)] public ToggleablePassiveAbilityGroup() { throw new NoImpl(0xffb880); }
}
