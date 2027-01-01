using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FaceToTarget : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _source;
        public bool _force;

        public override SourceType allowedSource
        {
            [Rva(0x1185640)] get { return SourceType.ALL; }
        }
        [Rva(0x11854a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11854a0); }
        [Rva(0x11855e0)] public FaceToTarget() { throw new NoImpl(0x11855e0); }
    }
}
