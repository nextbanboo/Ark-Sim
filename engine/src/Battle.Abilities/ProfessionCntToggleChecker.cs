using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ProfessionCntToggleChecker : ToggleablePassiveBuffAbility.Checker
{
    public ProfessionCategory _professionMask;
    public int _minCount;
    public bool _forceToggleFlag;
    public bool _checkMaxSameProfessionCount;
    public bool _checkMaxDifferentProfessionCount;
    public int m_conditionCount;
    public ListDict<ProfessionCategory, int> m_professionCount;

    [Rva(0xff5b70)] public override bool CheckInitialToggled() { return _CheckCondition(); }
    [Rva(0xff5bd0)] public override void LoadData(Blackboard blackboard) { m_conditionCount=blackboard==null?_minCount:blackboard.GetIntOrDefault("cnt",_minCount,true); }
    [Rva(0xff5c80)] public override void OnAttached() { var ep=BattleController.instance.eventPool;ep.On(BattleEvent.ON_UNIT_BORN,_OnCharacterChanged);ep.On(BattleEvent.ON_RALLYPOINT_REBORN,_OnCharacterChanged);ep.On(BattleEvent.ON_UNIT_FINISH,_OnCharacterChanged); }
    [Rva(0xff5ea0)] public override void OnDetached() { var ep=BattleController.instance.eventPool;ep.Remove(BattleEvent.ON_UNIT_BORN,_OnCharacterChanged);ep.Remove(BattleEvent.ON_RALLYPOINT_REBORN,_OnCharacterChanged);ep.Remove(BattleEvent.ON_UNIT_FINISH,_OnCharacterChanged); }
    [Rva(0xff60c0)] public bool _CheckCondition() { return m_conditionCount<=(_checkMaxSameProfessionCount?_CheckMaxSameProfessionCount():_checkMaxDifferentProfessionCount?_CheckMaxDifferentProfessionCount():_CheckProfessionCount()); }
    [Rva(0xff67a0)] public int _CheckProfessionCount() { int count=0;var units=BattleController.instance.unitManager.GetUnitsBySingleSide(SideType.ALLY);for(int i=0;i<units.count;i++)if(units[i].aliveOrDying&&units[i].playerSide==owner.playerSide&&_CheckProfession(units[i]))count++;return count; }
    [Rva(0xff6400)] public int _CheckMaxSameProfessionCount() { m_professionCount.Clear();var units=BattleController.instance.unitManager.GetUnitsBySingleSide(SideType.ALLY);for(int i=0;i<units.count;i++)if(units[i] is Character ch&&ch.aliveOrDying&&ch.playerSide==owner.playerSide&&_CheckProfession(units[i]))m_professionCount[ch.data.profession]++;int max=0;foreach(var pair in m_professionCount)if(pair.Value>max)max=pair.Value;return max; }
    [Rva(0xff6150)] public int _CheckMaxDifferentProfessionCount() { m_professionCount.Clear();var units=BattleController.instance.unitManager.GetUnitsBySingleSide(SideType.ALLY);for(int i=0;i<units.count;i++)if(units[i] is Character ch&&ch.aliveOrDying&&ch.playerSide==owner.playerSide&&_CheckProfession(units[i]))m_professionCount[ch.data.profession]++;return m_professionCount.Count; }
    [Rva(0xff6aa0)] public void _OnCharacterChanged(object arg) {
        if ((arg as Unit).side != owner.side) return;
        toggled = _CheckCondition();
        SetToggledInternal(toggled, _forceToggleFlag);
    }
    [Rva(0xff6950)] public bool _CheckProfession(Unit target) { if(target is not Character ch)return false;return _professionMask==0||(_professionMask&ch.data.profession)==ch.data.profession; }
    [Rva(0xff6c40)] public ProfessionCntToggleChecker() { throw new NoImpl(0xff6c40); }
}
