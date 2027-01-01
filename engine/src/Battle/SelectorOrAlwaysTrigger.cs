using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SelectorOrAlwaysTrigger : SelectorTrigger
{
    public IAlwaysTrigger m_ability;

    public override bool isReadyToTrig
    {
        [Rva(0xad9f00)] get { return true; }
    }
    [Rva(0xad9cf0)] public override void Reset(Entity owner, Ability ability) { base.Reset(owner,ability);m_ability=ability as IAlwaysTrigger; }
    [Rva(0xad9dc0)] public override bool Search(bool force) { if(m_ability!=null&&m_ability.CanAlwaysTrigger()){base.Search(true);return true;}return base.Search(true); } // 两边都是强制找，不等三帧一次的间隔
    [Rva(0xad9ea0)] public SelectorOrAlwaysTrigger() { throw new NoImpl(0xad9ea0); }
}
