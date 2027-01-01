using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InterruptEnemyCombat : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x1273360)] get { return SourceType.ALL; }
        }
        [Rva(0x1273130)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_ownerType) as Enemy;if(e==null||e.mainCombatAbility==null)return false;e.SetEnemyCombatWrapperInterrupted();return e.mainCombatAbility.InterruptIfNot(); }
        [Rva(0x1273300)] public InterruptEnemyCombat() { throw new NoImpl(0x1273300); }
    }
}
