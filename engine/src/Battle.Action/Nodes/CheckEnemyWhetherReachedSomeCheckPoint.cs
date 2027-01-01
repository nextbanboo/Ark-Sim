using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyWhetherReachedSomeCheckPoint : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _backToFront;
        public int _checkPointIndex;
        public string _indexBbKey;

        public override SourceType allowedSource
        {
            [Rva(0x12106f0)] get { return SourceType.ALL; }
        }
        [Rva(0x12103a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12103a0); }
        [Rva(0x1210680)] public CheckEnemyWhetherReachedSomeCheckPoint() { throw new NoImpl(0x1210680); }
    }
}
