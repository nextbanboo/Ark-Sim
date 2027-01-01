using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class RangedSelectorTrigger : SelectorTrigger
{
    public RangeSelector m_rangeSelector;

    [Rva(0xad8380)] public override bool Validator(Entity target) { if(!_IsHiddenToOwner(target)){var mask=BattleUtil.ConvertSideType(owner.side,SideType.ENEMY);if((target.side&mask)!=target.side||!target.isCamouflage)return true;}return m_rangeSelector.targetOptions.ignoreTargetFree; }
    [Rva(0xad8210)] public override void Awake() { base.Awake();m_rangeSelector=GetComponent<RangeSelector>(); }
    [Rva(0xad8490)] public RangedSelectorTrigger() { throw new NoImpl(0xad8490); }
}
