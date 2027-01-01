using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignRandomValueToBB : ActionNode
    {
        public string _targetKey;
        public string _minValueKey;
        public string _maxValueKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f2800)] get { return SourceType.ALL; }
        }
        [Rva(0x10f24a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f24a0); }
        [Rva(0x10f2720)] public AssignRandomValueToBB() { throw new NoImpl(0x10f2720); }
    }
}
