using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAllBlackboardFromAnotherBuff : ActionNode
    {
        public ActionTargetType _targetType;
        public string _buffKey;
        public bool _filterBuffSource;
        public ActionTargetType _sourceType;
        public bool _writeToSnapshotBuffBlackboard;
        public bool _writeToExecuteBlackboard;

        public override SourceType allowedSource
        {
            [Rva(0x10dc7e0)] get { return SourceType.ALL; }
        }
        [Rva(0x10dc570)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10dc570); }
        [Rva(0x10dc770)] public AssignAllBlackboardFromAnotherBuff() { throw new NoImpl(0x10dc770); }
    }
}
