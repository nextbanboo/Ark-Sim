using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddAttractToTargetRootTile : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1269950)] get { return SourceType.ALL; }
        }
        [Rva(0x1269710)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var enemy=GetActionTarget(ref snapshot,_targetType) as Enemy;var src=GetActionTarget(ref snapshot,_sourceType);if(src==null || enemy==null || snapshot.buff==null)return false;enemy.attractController.AddTileAttract(snapshot.buff,src.rootTile);return true; }
        [Rva(0x12698e0)] public AddAttractToTargetRootTile() { throw new NoImpl(0x12698e0); }
    }
}
