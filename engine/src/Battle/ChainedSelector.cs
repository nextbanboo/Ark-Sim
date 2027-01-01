using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ChainedSelector : RangeSelector
{
    public SideType _targetSide;
    public MotionMask _targetMotion;
    public EntityCategory _targetCategory;
    public bool _ignoreTargetFree;
    public int _maxTarget;
    public bool _excludeOwner;
    public bool _useChainPrefix;
    public bool _fixAllowRepetitionIfNoTarget;
    public ChainSelectorMaxTargetModifier _maxTargetModifier;
    public List<Entity> m_targets;
    public int m_maxTarget;

    public bool isAlly
    {
        [Rva(0xa6f2c0)] get { return _targetSide == SideType.ALLY; }
    }
    public override SideType targetSide
    {
        [Rva(0xa6f3e0)] get { return _targetSide; }
    }
    public override MotionMask targetMotion
    {
        [Rva(0xa6f380)] get { return _targetMotion; }
    }
    public override EntityCategory targetCategory
    {
        [Rva(0xa6f320)] get { return _targetCategory; }
    }
    public override bool ignoreTargetFree
    {
        [Rva(0xa6e620)] get { return _ignoreTargetFree; }
    }
    [Rva(0xa6f050)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);m_maxTarget=blackboard==null?_maxTarget:blackboard.GetIntOrDefault(_useChainPrefix?string.Format("chain.{0}","max_target"):"max_target",_maxTarget,true);if(_maxTargetModifier!=null)_maxTargetModifier.SetData(blackboard); }
    [Rva(0xa6e8c0)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { m_targets.Clear();var result=m_range.FindTargets_DISPOSE(pos,m_targetOptions,validateTargetFunc);var start=FindNearestTarget(result,pos);if(start==null)result.Clear();else{int n=m_maxTarget;if(_maxTargetModifier!=null)n=_maxTargetModifier.ResolveMaxTarget(n,start,owner);m_targets.Add(start);result.Clear();for(int i=0;i<n-1;i++){using(var nearby=m_range.FindTargets_DISPOSE(m_targets[m_targets.Count-1].mapPosition,m_targetOptions,validateTargetFunc)){if(isAlly&&_excludeOwner&&owner!=null)nearby.Remove(owner);var next=FindNearestTarget(nearby,m_targets[m_targets.Count-1].mapPosition);if(next==null)break;m_targets.Add(next);}}result.AddRange(m_targets);}OnPostFilter(result);return result; }
    [Rva(0xa6eff0)] public override void OnPostFilter(List<Entity> candidates) { }
    [Rva(0xa6ef90)] public override void OnPostFilter(List<Tile> candidates) { }
    [Rva(0xa6eee0)] public Entity FindNearestTarget(List<Entity> targets, Vector2 pos) { return ChainedSelectorUtil.FindNearestTarget(targets,pos,m_targets,_fixAllowRepetitionIfNoTarget); }
    [Rva(0xa6f200)] public ChainedSelector() { throw new NoImpl(0xa6f200); }

    public abstract partial class ChainSelectorMaxTargetModifier : MonoBehaviour
    {
        public string _blackboardPrefix;

        [Rva(0xa6bcb0)] public void SetData(Blackboard blackboard) { throw new NoImpl(0xa6bcb0); }
        public abstract int ResolveMaxTarget(int baseMaxTarget, Entity startTarget, Entity owner);
        [Rva(0xa6baa0)] public virtual void OnSetData(Blackboard blackboard) { throw new NoImpl(0xa6baa0); }
        [Rva(0xa6bc00)] public string PrefixedKey(string key) { throw new NoImpl(0xa6bc00); }
        [Rva(0xa6bd50)] public ChainSelectorMaxTargetModifier() { throw new NoImpl(0xa6bd50); }
    }
}
