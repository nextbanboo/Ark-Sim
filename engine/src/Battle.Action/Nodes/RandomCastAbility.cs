using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RandomCastAbility : ActionNode, IActionNodeSource
    {
        public TriggerAbility[] _abilities;

        public override SourceType allowedSource
        {
            [Rva(0x11c25f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c2300)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(_abilities==null)return false;var a=BattleController.randomImp.Uniform(_abilities);return a!=null && a.Execute(blackboard,sourceType,ref snapshot); }
        [Rva(0x11c2510)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x11c2510); }
        [Rva(0x11c2590)] public RandomCastAbility() { throw new NoImpl(0x11c2590); }
    }
}
