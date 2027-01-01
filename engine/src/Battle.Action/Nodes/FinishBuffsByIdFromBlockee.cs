using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishBuffsByIdFromBlockee : ActionNode
    {
        public string _buffKey;
        public bool _loadFromBlackboard;
        public bool _decCntIfStack;
        public bool _updateOverrideMap;
        public ActionTargetType _targetType;
        public bool _considerEnemyAsBlocker;

        public override SourceType allowedSource
        {
            [Rva(0x10ff630)] get { return SourceType.ALL; }
        }
        [Rva(0x10ff0e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ff0e0); }
        [Rva(0x10ff5c0)] public FinishBuffsByIdFromBlockee() { throw new NoImpl(0x10ff5c0); }
    }
}
