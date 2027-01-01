using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ParallelGroupSelector : RangeSelector
{
    public TargetSelector[] _selectorGroup;
    public bool _sortAsSelectorOrder;
    public FilterUtil.FilterType _postFilter;
    public bool _sortByTauntAtLast;
    public bool _limitTargetNum;
    public int _maxNum;
    public string _maxNumBlackboardKey;
    public bool _fixParentReset;
    public bool _excludedIdAtLast;
    public List<string> _excludedIds;
    public bool _onlyResizeWhenFilter;
    public bool _passOnlyIfSatisfyAll;
    public bool _ignoreTargetFree;
    public int m_maxTargetNum;
    public List<Tile> m_tiles;

    public bool limitTargetNum
    {
        [Rva(0xa902e0)] get { return _limitTargetNum; }
    }
    public bool excludedIdAtLast
    {
        [Rva(0xa90220)] get { return _excludedIdAtLast; }
    }
    public bool notSortAsSelectorOrder
    {
        [Rva(0xa90340)] get { return _sortAsSelectorOrder == false; }
    }
    public override SideType targetSide
    {
        [Rva(0xa90460)] get { return SideType.NONE; }
    }
    public override MotionMask targetMotion
    {
        [Rva(0xa90400)] get { return MotionMask.NONE; }
    }
    public override EntityCategory targetCategory
    {
        [Rva(0xa903a0)] get { return EntityCategory.NONE; }
    }
    public override bool ignoreTargetFree
    {
        [Rva(0xa90280)] get { return _ignoreTargetFree; }
    }
    [Rva(0xa8fd30)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { base.Reset(owner,ability,validator);for(int i=0,n=_selectorGroup.Length;i<n;i++)if(_selectorGroup[i]!=null)_selectorGroup[i].Reset(owner,ability,validator);if(_fixParentReset)base.Reset(owner,ability,validator); }
    [Rva(0xa8fef0)] public override void SetData(Blackboard blackboard) { for(int i=0,n=_selectorGroup.Length;i<n;i++)if(_selectorGroup[i]!=null)_selectorGroup[i].SetData(blackboard);m_maxTargetNum=_limitTargetNum?_maxNum:128;if(_limitTargetNum&&blackboard!=null)m_maxTargetNum=blackboard.GetIntOrDefault(_maxNumBlackboardKey,m_maxTargetNum,false); }
    [Rva(0xa8efd0)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { var result=BattleController.AllocateEntityList_DISPOSE();for(int i=0,n=_selectorGroup.Length;i<n;i++){if(_selectorGroup[i]==null)continue;using(var ts=_selectorGroup[i].FindTargets_DISPOSE(pos)){for(int j=0,count=ts?.Count??0;j<count;j++)if(!result.Contains(ts[j])&&(!_passOnlyIfSatisfyAll||i==0))result.Add(ts[j]);if(_passOnlyIfSatisfyAll&&i!=0)for(int j=(result?.Count??0)-1;j>=0;j--)if(!ts.Contains(result[j]))result.RemoveAt(j);}}OnPostFilter(result);return result; }
    [Rva(0xa8f960)] public override void OnPostFilter(List<Entity> candidates) {
        if (_excludedIdAtLast)
        {
            for (int i = candidates.Count - 1; i >= 0; i--)
                if (candidates[i] != null && _excludedIds.Contains(candidates[i].id))
                    candidates.RemoveAt(i);
        }
        if (!_onlyResizeWhenFilter)
            CollectionExtensions.Resize(candidates, Math.Min(candidates.Count, m_maxTargetNum));
        if (!_sortAsSelectorOrder)
        {
            if (!_sortByTauntAtLast)
                FilterUtil.Filter(candidates, owner, m_maxTargetNum, _postFilter);
            else
            {
                __c.__9__32_0 ??= new Comparison<Entity>(__c.__9._OnPostFilter_b__32_0);
                FilterUtil.FilterWithFilterByPriorCompFunc(candidates, owner, m_maxTargetNum, _postFilter, __c.__9__32_0);
            }
        }
    }
    [Rva(0xa8f3a0)] public override List<Tile> FindTiles(Vector2 pos) { throw new NoImpl(0xa8f3a0); }
    [Rva(0xa8f740)] public override void OnAbilityExtendUpdated(FP extend) { throw new NoImpl(0xa8f740); }
    [Rva(0xa8f8b0)] public override void OnPostFilter(List<Tile> candidates) { throw new NoImpl(0xa8f8b0); }
    [Rva(0xa900c0)] public ParallelGroupSelector() { throw new NoImpl(0xa900c0); }
}
