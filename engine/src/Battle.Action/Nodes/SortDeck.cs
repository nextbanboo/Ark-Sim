using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SortDeck : ActionNode
    {
        public ActionTargetType _source;

        public override SourceType allowedSource
        {
            [Rva(0x117b480)] get { return SourceType.ALL; }
        }
        [Rva(0x117b2a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_source) as Character;if(c==null)return false;BattleController.instance.SortDeckRuntime(c.playerSide,null);return true; }
        [Rva(0x117b420)] public SortDeck() { throw new NoImpl(0x117b420); }
    }
}
