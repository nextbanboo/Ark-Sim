using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EmitProjectileToTileUseSelector : ActionNode, IActionNodeSource, IProjectileSource
    {
        public bool _overwriteActions;
        public Projectile.Event _ev;
        public ActionNode[] _actions;
        public ActionTargetType _sourceType;
        public ActionTargetType _spawnSourceType;
        public string _abilityName;
        public string _projectileKey;
        public bool _assignBlackboardToProjectile;

        public override SourceType allowedSource
        {
            [Rva(0x11b7840)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11b7210)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b7210); }
        [Rva(0x11b7660)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x11b7660); }
        [Rva(0x11b76e0)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x11b76e0); }
        [Rva(0x11b7780)] public EmitProjectileToTileUseSelector() { throw new NoImpl(0x11b7780); }
    }
}
