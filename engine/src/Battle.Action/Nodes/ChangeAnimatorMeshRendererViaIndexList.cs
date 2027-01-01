using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ChangeAnimatorMeshRendererViaIndexList : ActionNode
    {
        public ActionTargetType _ownerType;
        public List<int> _rendererIndexList;
        public bool _enable;

        public override SourceType allowedSource
        {
            [Rva(0x126cdf0)] get { return SourceType.ALL; }
        }
        [Rva(0x126ca50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126ca50); }
        [Rva(0x126cd80)] public ChangeAnimatorMeshRendererViaIndexList() { throw new NoImpl(0x126cd80); }
    }
}
