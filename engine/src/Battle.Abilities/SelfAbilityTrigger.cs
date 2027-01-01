using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class SelfAbilityTrigger : AbilityStandard.Behaviour, IAbilityAttachment
{
    public TriggerTiming _timing;
    public Ability.FamilyGroupMask _mask;

    public Ability.FamilyGroupMask mask
    {
        [Rva(0x1078930)] get { return _mask; }
    }
    [Rva(0x1071390)] public virtual bool Preprocess(Entity target, Entity owner, Ability ability, Blackboard blackboard) { return true; }
    [Rva(0x10712b0)] public virtual bool ApplyAttackAction(Entity target, Entity owner, Ability ability, Blackboard blackboard) { throw new NoImpl(0x10712b0); }
    [Rva(0x10787e0)] public override void OnEvent(AbilityStandard.Event ev) { throw new NoImpl(0x10787e0); }
    [Rva(0x10786f0)] public void Apply(Entity target, Entity owner, Ability ability, Blackboard blackboard) { throw new NoImpl(0x10786f0); }
    [Rva(0x10788d0)] public SelfAbilityTrigger() { throw new NoImpl(0x10788d0); }

    public enum TriggerTiming
    {
        NONE = 0,
        ATTACK = 1,
    }
}
