using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class NearestRangeSelector : RangeSelector
{
    public SideType _targetSide;
    public MotionMask _targetMotion;
    public EntityCategory _targetCategory;
    public bool _ignoreTargetFree;
    public bool _limitTargetNum;
    public int _maxTargetNum;
    public int m_maxTargetNum;
    public Vector2 m_sortCenter;
    public Comparison<Entity> m_sortComparison;

    public bool IsLimitTargetNum
    {
        [Rva(0xa81750)] get { return _limitTargetNum; }
    }
    public override SideType targetSide
    {
        [Rva(0xa818d0)] get { return _targetSide; }
    }
    public override MotionMask targetMotion
    {
        [Rva(0xa81870)] get { return _targetMotion; }
    }
    public override EntityCategory targetCategory
    {
        [Rva(0xa81810)] get { return _targetCategory; }
    }
    public override bool ignoreTargetFree
    {
        [Rva(0xa817b0)] get { return _ignoreTargetFree; }
    }
    [Rva(0xa813a0)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);m_maxTargetNum=_limitTargetNum?_maxTargetNum:128;if(_limitTargetNum&&blackboard!=null)m_maxTargetNum=blackboard.GetIntOrDefault("max_target",_maxTargetNum,false); }
    [Rva(0xa81040)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { var r=m_range.FindTargets_DISPOSE(pos,m_targetOptions,validateTargetFunc);m_sortCenter=pos;m_sortComparison??=_CompareTarget;LegacySortUtil.LegacySort(r,m_sortComparison);OnPostFilter(r);CollectionExtensions.Shrink(r,m_maxTargetNum);return r; }
    [Rva(0xa81470)] public int _CompareTarget(Entity a, Entity b) { float da=(a.mapPosition-m_sortCenter).sqrMagnitude,db=(b.mapPosition-m_sortCenter).sqrMagnitude;if(MathUtil.LT(da,db))return -1;if(MathUtil.GT(da,db))return 1;if(MathUtil.GT(a.hatred,b.hatred))return -1;if(MathUtil.LT(a.hatred,b.hatred))return 1;return a.instanceUid<b.instanceUid?-1:1; }
    [Rva(0xa81340)] public override void OnPostFilter(List<Entity> candidates) { }
    [Rva(0xa812e0)] public override void OnPostFilter(List<Tile> candidates) { }
    [Rva(0xa816e0)] public NearestRangeSelector() { throw new NoImpl(0xa816e0); }
}
