using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InitForces : ActionNode
    {
        public ActionTargetType _targetType;
        public string _passBallForceKey;
        public string _slapShotForceKey;
        public string _clearanceForceKey;

        public override SourceType allowedSource
        {
            [Rva(0x1193070)] get { return SourceType.ALL; }
        }
        [Rva(0x1192de0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1192de0); }
        [Rva(0x1193000)] public InitForces() { throw new NoImpl(0x1193000); }
    }
}
