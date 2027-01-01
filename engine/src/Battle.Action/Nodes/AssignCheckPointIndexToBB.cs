using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignCheckPointIndexToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _indexBbKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f0bc0)] get { return SourceType.ALL; }
        }
        [Rva(0x10f0940)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f0940); }
        [Rva(0x10f0b50)] public AssignCheckPointIndexToBB() { throw new NoImpl(0x10f0b50); }
    }
}
