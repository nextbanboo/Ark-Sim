using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyRuntimeRouteUseBranchRoute : ActionNode
    {
        public ActionTargetType _target;
        public string _branchKey;
        public string _indexKey;
        public bool _addIntoExtraRuntimeRouteStartPointAsKey;

        public override SourceType allowedSource
        {
            [Rva(0x128a260)] get { return SourceType.ALL; }
        }
        [Rva(0x1289e50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1289e50); }
        [Rva(0x128a1b0)] public ModifyRuntimeRouteUseBranchRoute() { throw new NoImpl(0x128a1b0); }
    }
}
