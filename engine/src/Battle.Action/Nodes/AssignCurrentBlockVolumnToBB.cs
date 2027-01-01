using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignCurrentBlockVolumnToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e1b50)] get { return SourceType.ALL; }
        }
        [Rva(0x10e1960)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e1960); }
        [Rva(0x10e1af0)] public AssignCurrentBlockVolumnToBB() { throw new NoImpl(0x10e1af0); }
    }
}
