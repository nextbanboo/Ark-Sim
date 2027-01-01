using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FaceToLOrRViaMoreTargets : ActionNode
    {
        public ActionTargetType _ownerType;
        public TargetOptions _targetOptions;

        public override SourceType allowedSource
        {
            [Rva(0x1271190)] get { return SourceType.ALL; }
        }
        [Rva(0x1270c10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1270c10); }
        [Rva(0x1271120)] public FaceToLOrRViaMoreTargets() { throw new NoImpl(0x1271120); }
    }
}
