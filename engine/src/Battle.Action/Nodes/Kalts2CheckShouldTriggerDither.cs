using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Kalts2CheckShouldTriggerDither : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1273660)] get { return SourceType.ALL; }
        }
        [Rva(0x12733c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_target) as Character;if(c==null||c.animator==null)return false;return Map.instance.TryGetCharacterByPos(c.gridPosition+GridPosition.GRID_UP,out var x)&&BattleUtil.IsCharacter(x); }
        [Rva(0x12735f0)] public Kalts2CheckShouldTriggerDither() { throw new NoImpl(0x12735f0); }
    }
}
