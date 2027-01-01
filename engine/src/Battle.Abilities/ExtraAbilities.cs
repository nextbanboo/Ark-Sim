using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ExtraAbilities : AbilityStandard.Behaviour
{
    public Ability[] _abilities;
    public bool _useExtraAbilitySignal;

    [Rva(0x1086720)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);for(int i=0,n=_abilities.Length;i<n;i++){var op=options;op.signalId=_useExtraAbilitySignal?string.Format("{0}.{1}",options.signalId,_abilities[i].name):options.signalId;_abilities[i].SetData(owner,op);} }
    [Rva(0x10865b0)] public override void OnEvent(AbilityStandard.Event ev) { base.OnEvent(ev);if((int)ev==0){var o=owner;for(int i=0,n=_abilities.Length;i<n;i++)_abilities[i].Attach(o);}else if((int)ev==1)for(int i=0,n=_abilities.Length;i<n;i++)_abilities[i].Detach(); }
    [Rva(0x1086950)] public ExtraAbilities() { throw new NoImpl(0x1086950); }
}
