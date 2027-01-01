using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Kalts2Selector : AdvancedSelector
{
    public string _mon3terId;

    [Rva(0xa7ebd0)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { var list=m_range.FindTargets_DISPOSE(pos,m_targetOptions,validateTargetFunc);for(int i=(list?.Count??0)-1;i>=0;i--){var e=list[i];if(e!=null && e.isHealFree && e.id!=_mon3terId)list.RemoveAt(i);}BattleController.instance.logger.LogExtraBattleInfoMaxCount((ExtraLogType)0,m_ExtraLogIds,list.Count);OnPostFilter(list);return list; }
    [Rva(0xa7ef20)] public Kalts2Selector() { throw new NoImpl(0xa7ef20); }
}
