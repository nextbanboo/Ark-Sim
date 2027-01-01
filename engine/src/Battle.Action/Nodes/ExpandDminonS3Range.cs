using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ExpandDminonS3Range : ActionNode
    {
        public ActionTargetType _ownerType;
        public ActionTargetType _targetType;
        public string _rangeIdKey;

        public override SourceType allowedSource
        {
            [Rva(0x125e150)] get { return SourceType.ALL; }
        }
        [Rva(0x125ddb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125ddb0); }
        [Rva(0x125e0c0)] public ExpandDminonS3Range() { throw new NoImpl(0x125e0c0); }
    }
}
