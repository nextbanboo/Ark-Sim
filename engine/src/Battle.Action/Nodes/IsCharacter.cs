using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsCharacter : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x121b0c0)] get { return SourceType.ALL; }
        }
        [Rva(0x121afb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return BattleUtil.IsCharacter(GetActionTarget(ref snapshot,_targetType)); }
        [Rva(0x121b050)] public IsCharacter() { throw new NoImpl(0x121b050); }
    }
}
