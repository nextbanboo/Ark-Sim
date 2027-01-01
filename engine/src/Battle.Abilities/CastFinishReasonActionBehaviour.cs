using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class CastFinishReasonActionBehaviour : AbilityStandard.Behaviour, IActionNodeSource
{
    public Ability.FinishReason _reason;
    public bool _isReasonMatch;
    public ActionArray _actions;

    [Rva(0x10832a0)] public override void OnCastFinish(Ability.FinishReason reason) { base.OnCastFinish(reason); if ((reason == _reason) != _isReasonMatch) return; var guard = BattleController.instance.context.BeginChangeGard(); try { guard.source = owner; guard.ability = ability; Torappu.Battle.Action.ActionUtil.RunActions(_actions.Value, (Torappu.Battle.Action.ActionNode.SourceType)2, ability.blackboard); } finally { guard.Dispose(); } }
    [Rva(0x1083200)] public void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0x1083200); }
    [Rva(0x1083450)] public CastFinishReasonActionBehaviour() { throw new NoImpl(0x1083450); }
}
