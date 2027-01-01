using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FaceToDirectionViaMoreTargets : ActionNode
    {
        public ActionTargetType _ownerType;
        public TargetOptions _targetOptions;
        public string _rangeId;
        public bool _checkBuildableType;
        public BuildableType _buildableType;

        public override SourceType allowedSource
        {
            [Rva(0x1270bb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1270570)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1270570); }
        [Rva(0x1270b40)] public FaceToDirectionViaMoreTargets() { throw new NoImpl(0x1270b40); }
        [Rva(0x1270960)] public bool _Execute_b__7_0(Entity entity) { throw new NoImpl(0x1270960); }
    }
}
