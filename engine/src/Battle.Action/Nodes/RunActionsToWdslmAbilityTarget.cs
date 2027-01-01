using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RunActionsToWdslmAbilityTarget : ActionNode, IActionNodeSource
    {
        public string _abilityName;
        public ActionTargetType _sourceType;
        public Torappu.Battle.Abilities.WdslmsStandAbility.ActionsTargetType _actionTargetType;
        public ActionNode[] _actionsToTarget;

        public override SourceType allowedSource
        {
            [Rva(0x11c4450)] get { return SourceType.ALL; }
        }
        [Rva(0x11c40e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c40e0); }
        [Rva(0x11c4330)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x11c4330); }
        [Rva(0x11c43b0)] public RunActionsToWdslmAbilityTarget() { throw new NoImpl(0x11c43b0); }
    }
}
