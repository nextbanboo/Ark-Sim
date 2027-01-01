using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RemoveFearTargetTiles : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x128b6d0)] get { return SourceType.ALL; }
        }
        [Rva(0x128b4e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType) as Enemy;if(x==null||snapshot.buff==null)return false;x.fearController.RemoveFearTargetTiles(snapshot.buff);return true; }
        [Rva(0x128b660)] public RemoveFearTargetTiles() { throw new NoImpl(0x128b660); }
    }
}
