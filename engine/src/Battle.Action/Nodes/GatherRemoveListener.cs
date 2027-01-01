using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GatherRemoveListener : ActionNode
    {
        public ActionTargetType _target;
        public bool _convertWhenRemove;

        public override SourceType allowedSource
        {
            [Rva(0x11cb2f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11cb0e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cb0e0); }
        [Rva(0x11cb290)] public GatherRemoveListener() { throw new NoImpl(0x11cb290); }
    }
}
