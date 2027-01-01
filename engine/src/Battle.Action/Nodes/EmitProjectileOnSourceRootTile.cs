using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EmitProjectileOnSourceRootTile : ActionNode, IActionNodeSource
    {
        public bool _overwriteActions;
        public Projectile.Event _ev;
        public ActionNode[] _actions;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11b66a0)] get { return (SourceType)0x7; }
        }
        [Rva(0x11b6280)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b6280); }
        [Rva(0x11b65b0)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x11b65b0); }
        [Rva(0x11b6630)] public EmitProjectileOnSourceRootTile() { throw new NoImpl(0x11b6630); }
    }
}
