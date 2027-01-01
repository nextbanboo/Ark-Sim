using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SelfSelectorInCertainCondition : SelfSelector
{
    public bool _checkHpRatioCondition;
    public float _maxRatio;
    public bool _checkNotContainBuffs;
    public bool _checkContainBuffs;
    public bool _checkBuffStackCount;
    public uint _buffStackCount;
    public CompareType _buffStackCountCompareType;
    public bool _buffStackCountFromBB;
    public string _buffStackCountBBKey;
    public string[] _buffKeys;
    public bool _checkDistToExit;
    public CompareType _distToExitCompareType;
    public string _distToExitBBKey;
    public FP m_maxRatio;
    public uint m_buffStackCount;
    public FP m_distToExit;
    public ObjectPtr<Enemy> m_enemyPtr;

    public bool checkDistToExit
    {
        [Rva(0xa94f10)] get { return _checkDistToExit; }
    }
    [Rva(0xa942f0)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { var result=BattleController.AllocateEntityList_DISPOSE();if(_CheckSelfMeetCertainConditions())result.Add(owner);return result; }
    [Rva(0xa94570)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);m_maxRatio=(FP)_maxRatio;m_buffStackCount=_buffStackCount;if(blackboard==null)return;m_maxRatio=blackboard.GetFpOrDefault("max_hp_ratio",(FP)_maxRatio,true);if(_checkBuffStackCount&&_buffStackCountFromBB&&!string.IsNullOrEmpty(_buffStackCountBBKey))m_buffStackCount=unchecked((uint)blackboard.GetIntOrDefault(_buffStackCountBBKey,(int)_buffStackCount,true));if(_checkDistToExit)m_distToExit=blackboard.GetFpOrDefault(_distToExitBBKey,(FP)0,true); }
    [Rva(0xa94420)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { base.Reset(owner,ability,validator);if(_checkDistToExit)m_enemyPtr=owner as Enemy; }
    [Rva(0xa94840)] public bool _CheckSelfMeetCertainConditions() { if(owner==null||!owner.alive)return false;bool ok=!_checkHpRatioCondition||MathUtil.LT(owner.hpRatio,m_maxRatio);if(_checkNotContainBuffs){foreach(var k in _buffKeys)ok &= !owner.ContainsBuff(k);}else if(_checkContainBuffs){foreach(var k in _buffKeys)if(!owner.ContainsBuff(k)){ok=false;break;}}if(_checkBuffStackCount){foreach(var k in _buffKeys){int cnt=owner.ContainsBuff(k)?owner.GetBuffStackCount(k):0;ok &= MathUtil.GetCompareFuncFP(_buffStackCountCompareType)((FP)cnt,(FP)m_buffStackCount);}}if(_checkDistToExit){if(!BattleUtil.ValidAndAlive(m_enemyPtr))return false;var d=m_enemyPtr.Lock().distToExit;ok &= MathUtil.GetCompareFuncFP(_distToExitCompareType)((FP)d,m_distToExit);}return ok; }
    [Rva(0xa94dd0)] public SelfSelectorInCertainCondition() { throw new NoImpl(0xa94dd0); }
}
