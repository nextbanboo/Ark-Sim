using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class GroupSelector : RangeSelector
{
    public List<TargetSelector> _rangeSelectorsList;
    public bool _limitTargetNum;
    public int _maxNum;
    public string _maxNumBlackboardKey;
    public RangeSelector _overrideSelector;
    public bool _selectable;
    public bool _distinctTargets;
    public int m_maxTargetNum;

    public bool limitTargetNum
    {
        [Rva(0xa7e040)] get { return _limitTargetNum; }
    }
    public override SideType targetSide
    {
        [Rva(0xa7e260)] get { return _overrideSelector!=null?_overrideSelector.targetSide:0; }
    }
    public override MotionMask targetMotion
    {
        [Rva(0xa7e180)] get { return _overrideSelector!=null?_overrideSelector.targetMotion:0; }
    }
    public override EntityCategory targetCategory
    {
        [Rva(0xa7e0a0)] get { return _overrideSelector!=null?_overrideSelector.targetCategory:0; }
    }
    public override bool ignoreTargetFree
    {
        [Rva(0xa7df60)] get { return _overrideSelector!=null&&_overrideSelector.ignoreTargetFree; }
    }
    [Rva(0xa7d880)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { base.Reset(owner,ability,validator);foreach(var s in _rangeSelectorsList)if(s!=null)s.Reset(owner,ability,validator); }
    [Rva(0xa7da60)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);foreach(var s in _rangeSelectorsList)if(s!=null)s.SetData(blackboard);m_maxTargetNum=_limitTargetNum?_maxNum:128;if(_limitTargetNum&&blackboard!=null)m_maxTargetNum=blackboard.GetIntOrDefault(_maxNumBlackboardKey,m_maxTargetNum,false); }
    [Rva(0xa7d470)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { var all=BattleController.AllocateEntityList_DISPOSE();for(int i=0;i<_rangeSelectorsList.Count;i++){var s=_rangeSelectorsList[i];if(s==null)continue;using(var ts=s.FindTargets_DISPOSE(pos)){if(!_selectable)_AddTargets(all,ts);else if((ts?.Count??0)>0){_AddTargets(all,ts);break;}}}OnPostFilter(all);return all; }
    [Rva(0xa7d720)] public override void OnPostFilter(List<Entity> candidates) { int size=Math.Min(candidates.Count,m_maxTargetNum);if(size<candidates.Count)candidates.RemoveRange(size,candidates.Count-size); }
    [Rva(0xa7dd50)] public void _AddTargets(List<Entity> candidates, ReusableList<Entity> targets) { if(!_distinctTargets)candidates.AddRange(targets);else{int n=targets?.Count??0;for(int i=0;i<n;i++)if(!candidates.Contains(targets[i]))candidates.Add(targets[i]);} }
    [Rva(0xa7d7d0)] public override void OnPostFilter(List<Tile> candidates) { throw new NoImpl(0xa7d7d0); }
    [Rva(0xa7dca0)] public override bool VerifyTarget(List<Entity> candidates) { throw new NoImpl(0xa7dca0); }
    [Rva(0xa7dec0)] public GroupSelector() { throw new NoImpl(0xa7dec0); }
}
