using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EmitDirectionalMapEdgeProjectileVolley : ActionNode, IProjectileSource
    {
        public ActionTargetType _ownerType;
        public string _projectileKey;
        public int _halfWidth;
        public string _halfWidthKey;
        public bool _shiftLaneWindowAtMapEdge;
        public bool _emitSingleTileLane;
        public bool _registerExtraBlackboard;
        public float _heightOverHighland;
        public float _forwardExtension;
        public string _forwardExtensionKey;
        public float _maxBackDistance;
        public string _maxBackDistanceKey;
        public bool _createSharedActionBlackboard;

        public override SourceType allowedSource
        {
            [Rva(0x11b45f0)] get { return (SourceType)0x7; }
        }
        [Rva(0x11b43c0)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x11b43c0); }
        [Rva(0x11b38a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b38a0); }
        [Rva(0x11b4460)] public static Ability _ResolveAbility(SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b4460); }
        [Rva(0x11b4570)] public EmitDirectionalMapEdgeProjectileVolley() { throw new NoImpl(0x11b4570); }
    }
}
