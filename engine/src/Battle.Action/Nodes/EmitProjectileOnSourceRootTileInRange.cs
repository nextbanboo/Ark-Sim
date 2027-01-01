using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EmitProjectileOnSourceRootTileInRange : ActionNode, IActionNodeSource
    {
        public bool _overwriteActions;
        public Projectile.Event _ev;
        public ActionNode[] _actions;
        public ActionTargetType _sourceType;
        public string _rangeId;
        public bool _includeSourceRootTile;

        public override SourceType allowedSource
        {
            [Rva(0x11b6220)] get { return (SourceType)0x7; }
        }
        [Rva(0x11b5bb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b5bb0); }
        [Rva(0x11b6110)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x11b6110); }
        [Rva(0x11b6190)] public EmitProjectileOnSourceRootTileInRange() { throw new NoImpl(0x11b6190); }
    }
}
