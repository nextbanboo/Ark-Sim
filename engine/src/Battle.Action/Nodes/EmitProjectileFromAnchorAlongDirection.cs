using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EmitProjectileFromAnchorAlongDirection : ActionNode, IProjectileSource, IEffectSource
    {
        public ActionTargetType _ownerType;
        public string _projectileKey;
        public string _anchorUidKey;
        public bool _useCachedAnchor;
        public int _distance;
        public bool _useOwnerRange;
        public string _effectKey;
        public bool _useDeployDirectionForEffect;
        public List<Tile> m_tiles;

        public override SourceType allowedSource
        {
            [Rva(0x126fbd0)] get { return (SourceType)0x7; }
        }
        [Rva(0x126f040)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126f040); }
        [Rva(0x126f6e0)] public int _GetFarthestForwardDistance(Character owner) { throw new NoImpl(0x126f6e0); }
        [Rva(0x126f640)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x126f640); }
        [Rva(0x126f5a0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x126f5a0); }
        [Rva(0x126faa0)] public EmitProjectileFromAnchorAlongDirection() { throw new NoImpl(0x126faa0); }
    }
}
