using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignHostGridPositionToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _gridRowKey;
        public string _gridColKey;
        public bool _useConstLocationKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e5580)] get { return SourceType.ALL; }
        }
        [Rva(0x10e5290)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e5290); }
        [Rva(0x10e5520)] public AssignHostGridPositionToBB() { throw new NoImpl(0x10e5520); }
    }
}
