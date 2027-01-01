using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act33SideEmitManagedProjectile : ActionNode, IActionNodeSource, IProjectileSource
    {
        public ActionTargetType _sourceType;
        public Entity.MountPointType _mountPoint;
        public Projectile.Event _ev;
        public ActionNode[] _actions;
        public bool _overwriteActions;
        public ActionTargetType _targetType;
        public string _projectileKey;

        public override SourceType allowedSource
        {
            [Rva(0x10af6e0)] get { return SourceType.ALL; }
        }
        [Rva(0x10aefd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10aefd0); }
        [Rva(0x10af520)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x10af520); }
        [Rva(0x10af5a0)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x10af5a0); }
        [Rva(0x10af640)] public Act33SideEmitManagedProjectile() { throw new NoImpl(0x10af640); }
    }
}
