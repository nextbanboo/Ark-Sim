using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class GroupTrigger : TargetTrigger
{
    public TargetTrigger[] _triggers;
    public CheckType _checkType;
    public bool _resetTriggers;
    public bool _isOverrideSelector;
    public TargetSelector _overrideSelector;
    public bool _useRealCheckTargetIn;
    public ObjectPtr<Entity> m_lastTarget;

    public override Entity target
    {
        [Rva(0xad1f10)] get { return m_lastTarget.Lock(); }
    }
    public override bool isReadyToTrig
    {
        [Rva(0xad1dc0)] get { return _triggers.Length!=0; }
    }
    public override TargetSelector selector
    {
        [Rva(0xad1e30)] get { throw new NoImpl(0xad1e30); }
    }
    [Rva(0xad15c0)] public override bool CheckTargetIn(ILocatable target) { throw new NoImpl(0xad15c0); }
    [Rva(0xad1780)] public override void Reset(Entity owner, Ability ability) { base.Reset(owner,ability);m_lastTarget=(Entity)null;if(_resetTriggers){var ts=_triggers;foreach(var t in ts)t.Reset(owner,ability);} }
    [Rva(0xad1af0)] public override void SetData(Blackboard blackboard) { foreach(var trigger in _triggers)trigger.SetData(blackboard); }
    [Rva(0xad18d0)] public override bool Search(bool force) { if((_triggers?.Length??0)>0){if(_checkType==CheckType.AT_LEAST_ONE){foreach(var t in _triggers)if(t.Search(force)){m_lastTarget=t.target;return true;}}else if(_checkType==CheckType.ALL){foreach(var t in _triggers)if(!t.Search(force))return false;m_lastTarget=_triggers[0].target;return true;}}return false; }
    [Rva(0xad1cf0)] public GroupTrigger() { throw new NoImpl(0xad1cf0); }

    public enum CheckType
    {
        AT_LEAST_ONE = 0,
        ALL = 1,
    }
}
