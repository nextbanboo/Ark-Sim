using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBlockerGroupTag : ActionNode
    {
        public string _tag;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x121fde0)] get { return SourceType.ALL; }
        }
        [Rva(0x121fb80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121fb80); }
        [Rva(0x121fd70)] public CheckBlockerGroupTag() { throw new NoImpl(0x121fd70); }
    }
}
