using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class RandomSelector : RangeSelector
{
    public SideType _targetSide;
    public MotionMask _targetMotion;
    public EntityCategory _targetCategory;
    public int _selectNum;
    public bool _excludeSelf;
    public bool _alwaysAppendSelf;
    public bool _ignoreTargetFree;
    public bool _ignoreHealFree;
    public bool _needProfessionMask;
    public ProfessionCategory _professionMask;
    public int m_selectNum;

    public bool limitTargetNum
    {
        [Rva(0xa90bc0)] get { return false; }
    }
    public override SideType targetSide
    {
        [Rva(0xa90e50)] get { return _targetSide; }
    }
    public override MotionMask targetMotion
    {
        [Rva(0xa90df0)] get { return _targetMotion; }
    }
    public override EntityCategory targetCategory
    {
        [Rva(0xa90d90)] get { return _targetCategory; }
    }
    public override bool ignoreTargetFree
    {
        [Rva(0xa90b60)] get { return _ignoreTargetFree; }
    }
    public override bool ignoreHealFree
    {
        [Rva(0xa90b00)] get { return _ignoreHealFree; }
    }
    public override ProfessionCategory professionMask
    {
        [Rva(0xa90c80)] get { return _needProfessionMask?_professionMask:(ProfessionCategory)0; }
    }
    public bool excludeSelf
    {
        [Rva(0xa90aa0)] get { return _excludeSelf; }
    }
    public int selectNum
    {
        [Rva(0xa90d30)] get { return m_selectNum; }
    }
    public bool alwaysAppendSelf
    {
        [Rva(0xa90a40)] get { return _alwaysAppendSelf; }
    }
    public bool needProfessionMask
    {
        [Rva(0xa90c20)] get { return _needProfessionMask; }
    }
    [Rva(0xa90830)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);m_selectNum=blackboard==null?_selectNum:blackboard.GetIntOrDefault("max_target",_selectNum,true); }
    [Rva(0xa904c0)] public override void OnPostFilter(List<Entity> candidates) { if(_excludeSelf)candidates.Remove(owner);if(candidates.Count>0){int length=candidates.Count;if(m_selectNum<1)candidates.Clear();else{if(m_selectNum<=length)length=m_selectNum;BattleController.randomImp.Shuffle(candidates,length);CollectionExtensions.Resize(candidates,length);}}if(_alwaysAppendSelf&&!candidates.Contains(owner))candidates.Add(owner); }
    [Rva(0xa907d0)] public override void OnPostFilter(List<Tile> candidates) { }
    [Rva(0xa909b0)] public RandomSelector() { throw new NoImpl(0xa909b0); }
}
