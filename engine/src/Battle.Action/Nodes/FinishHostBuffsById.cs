using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishHostBuffsById : ActionNode
    {
        public string _buffKey;
        public bool _loadFromBlackboard;
        public bool _decCntIfStack;
        public bool _updateOverrideMap;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1100020)] get { return SourceType.ALL; }
        }
        [Rva(0x10ffd90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ffd90); }
        [Rva(0x10fffb0)] public FinishHostBuffsById() { throw new NoImpl(0x10fffb0); }
    }
}
