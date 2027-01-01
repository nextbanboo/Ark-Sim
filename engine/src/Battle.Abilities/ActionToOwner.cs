using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ActionToOwner : AbilityStandard.Behaviour, IActionNodeSource
{
    public AbilityStandard.Event _runActionOnEvent;
    public ActionArray _actions;
    public bool _onlyRunOnce;
    public bool m_run;

    [Rva(0x104bcf0)] public override void OnCastStart() { m_run=false; }
    [Rva(0x104bd50)] public override void OnEvent(AbilityStandard.Event ev) { if(ev==_runActionOnEvent && (!_onlyRunOnce || !m_run)){_RunActions();m_run=true;} }
    [Rva(0x104bc60)] public void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0x104bc60); }
    [Rva(0x104bdf0)] public void _RunActions() { if(ability.owner==null)return;var guard=BattleController.instance.context.BeginChangeGard();guard.ability=ability;guard.target=owner;guard.source=owner;Torappu.Battle.Action.ActionUtil.RunActions(_actions.Value,(Torappu.Battle.Action.ActionNode.SourceType)2,ability.blackboard); guard.Dispose(); }
    [Rva(0x104bff0)] public ActionToOwner() { throw new NoImpl(0x104bff0); }
}
