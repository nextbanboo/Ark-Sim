using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class BrownbTalent_1 : PassiveBuffAbility, IAbilityAttachment
{
    public BuffData _stackBuff;
    public FamilyGroupMask _targetFamilyMask;
    public bool _onlyApplyOnFirstSpell;
    public bool _ignoreOwnerAsTarget;
    public string m_overrideKey;
    public int m_additionalStackCnt;
    public ObjectPtr<Entity> m_lastTarget;
    public Buff.OverrideGroup m_lastOverrideGroup;

    [Rva(0x1013de0)] public override IList<BuffData> GetPassiveBuffs() { return null; }
    [Rva(0x1013cf0)] public override void DoSetData(Entity owner, Options options) { throw new NoImpl(0x1013cf0); }
    [Rva(0x1013b20)] public override void DoAttach(Entity owner) { throw new NoImpl(0x1013b20); }
    [Rva(0x1013800)] public void Apply(Entity target, Entity owner, Ability ability, Blackboard externalBlackboard) { throw new NoImpl(0x1013800); }
    [Rva(0x1013e40)] public override void OnAttached() { throw new NoImpl(0x1013e40); }
    [Rva(0x1013ed0)] public override void OnDetached() { throw new NoImpl(0x1013ed0); }
    [Rva(0x1013f60)] public BrownbTalent_1() { throw new NoImpl(0x1013f60); }
}
