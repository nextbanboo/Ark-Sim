using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class VerifyTargetWithCertainSource : ActionNode
    {
        public SideTypeIndex _sourceType;
        public ActionTargetType _target;
        public TargetOptions _targetOptions;

        public override SourceType allowedSource
        {
            [Rva(0x1233080)] get { return SourceType.ALL; }
        }
        [Rva(0x1232f10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1232f10); }
        [Rva(0x1233020)] public VerifyTargetWithCertainSource() { throw new NoImpl(0x1233020); }
    }
}
