using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class OnRallyPointLikeReborn : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1263150)] get { return SourceType.ALL; }
        }
        [Rva(0x1262ee0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_targetType) as Character;if(c==null)return false;c.rootTile.OnRallyPointLikeFakeDeath(c);c.OnRallyPointLikeReborn();BattleController.instance.eventPool.Emit((BattleEvent)30,c);return true; }
        [Rva(0x12630f0)] public OnRallyPointLikeReborn() { throw new NoImpl(0x12630f0); }
    }
}
