using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GatherDropItem : ActionNode
    {
        public ActionTargetType _target;
        public string _resourceTypeKey;
        public string _dropCountKey;

        public override SourceType allowedSource
        {
            [Rva(0x11ca310)] get { return SourceType.ALL; }
        }
        [Rva(0x11c9c80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c9c80); }
        [Rva(0x11ca2b0)] public GatherDropItem() { throw new NoImpl(0x11ca2b0); }
    }
}
