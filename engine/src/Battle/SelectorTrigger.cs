using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SelectorTrigger : TargetTrigger
{
    public const int SEARCH_TARGET_TICK = 3;
    public bool _keepTarget;
    public int _minTargetNum;
    public int _overrideSearchTargetTick;
    public TargetSelector m_selector;
    public ObjectPtr<Entity> m_lastTarget;
    public CompoundPeriodicTicker m_findTargetTicker;

    public override Entity target
    {
        [Rva(0xadb120)] get { return m_lastTarget.Lock(); }
    }
    public Entity owner
    {
        [Rva(0xadb050)] get { return m_selector.owner; }
    }
    public override TargetSelector selector
    {
        [Rva(0xadb0c0)] get { return m_selector; }
    }
    [Rva(0xadabc0)] public override void SetData(Blackboard blackboard) { m_selector.SetData(blackboard); }
    [Rva(0xada680)] public override void Reset(Entity owner, Ability ability) { base.Reset(owner,ability);m_selector.Reset(owner,ability,Validator);m_lastTarget=(Entity)null; if (_overrideSearchTargetTick < 0) m_findTargetTicker.Reset(BattleController.isDeterministic,false); else m_findTargetTicker.Reset(BattleController.isDeterministic,_overrideSearchTargetTick,false); }
    [Rva(0xada880)] public override bool Search(bool force) { if(!m_findTargetTicker.isReady && !force)return false; m_findTargetTicker.Next();var previous=m_lastTarget.Lock();using(var found=m_selector.FindTargets_DISPOSE(owner)){if(found.Count<_minTargetNum){m_lastTarget=(Entity)null;return false;}if(_keepTarget && previous!=null && found.Contains(previous))return true; m_lastTarget=found.Count>0?found[0]:null; return m_lastTarget!=(ObjectPtr<Entity>)(Entity)null;} }
    [Rva(0xada490)] public override bool CheckTargetIn(ILocatable target) { return m_selector.CheckTargetIn(target); }
    [Rva(0xada5a0)] public override void OnAbilityExtendUpdated(FP extend) { m_selector.OnAbilityExtendUpdated(extend); }
    [Rva(0xadad00)] public virtual bool Validator(Entity target) { if(_IsHiddenToOwner(target))return false;if((target.side&BattleUtil.ConvertSideType(owner.side,SideType.ENEMY))==target.side)return !target.isCamouflage;return true; }
    [Rva(0xadade0)] public bool _IsHiddenToOwner(Entity target) { if((target.side&BattleUtil.ConvertSideType(m_selector.owner.side,SideType.ALLY))!=target.side)return target.isHidden;return target.isHiddenToAlly; }
    [Rva(0xada410)] public virtual void Awake() { m_selector=GetComponent<TargetSelector>(); }
    [Rva(0xada530)] public void FixedUpdate() { m_findTargetTicker.Tick(); }
    [Rva(0xadaf20)] public SelectorTrigger() { throw new NoImpl(0xadaf20); }
}
