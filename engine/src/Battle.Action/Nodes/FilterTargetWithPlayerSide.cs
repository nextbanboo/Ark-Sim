using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterTargetWithPlayerSide : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _source;
        public bool filterMapLayer;
        public bool filterTargetPlayerSide;
        public bool filterSourcePlayerSide;

        public override SourceType allowedSource
        {
            [Rva(0x11bab50)] get { return SourceType.ALL; }
        }
        [Rva(0x11ba780)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ba780); }
        [Rva(0x11baae0)] public FilterTargetWithPlayerSide() { throw new NoImpl(0x11baae0); }
    }
}
