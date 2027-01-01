using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishOneBuffById : ActionNode
    {
        public string _buffKey;
        public bool _loadFromBlackboard;
        public ActionTargetType _targetType;
        public bool _checkBuffFinished;

        public override SourceType allowedSource
        {
            [Rva(0x1100230)] get { return SourceType.ALL; }
        }
        [Rva(0x1100080)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1100080); }
        [Rva(0x11001c0)] public FinishOneBuffById() { throw new NoImpl(0x11001c0); }
    }
}
