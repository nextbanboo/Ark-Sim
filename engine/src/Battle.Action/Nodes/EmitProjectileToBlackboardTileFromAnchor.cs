using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EmitProjectileToBlackboardTileFromAnchor : ActionNode, IProjectileSource
    {
        public ActionTargetType _ownerType;
        public string _projectileKey;
        public string _anchorUidKey;
        public bool _useCachedAnchor;
        public string _rowKey;
        public string _colKey;

        public override SourceType allowedSource
        {
            [Rva(0x125c460)] get { return (SourceType)0x7; }
        }
        [Rva(0x125bf30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125bf30); }
        [Rva(0x125c2c0)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x125c2c0); }
        [Rva(0x125c360)] public EmitProjectileToBlackboardTileFromAnchor() { throw new NoImpl(0x125c360); }
    }
}
