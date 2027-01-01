using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessAssignChessCntToBB : ActionNode
    {
        public ActionTargetType _target;
        public string _assignKey;
        public bool _assignSameId;
        public bool _assignGoldenChess;

        public override SourceType allowedSource
        {
            [Rva(0x10cc2f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10cbe60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10cbe60); }
        [Rva(0x10cc290)] public AutoChessAssignChessCntToBB() { throw new NoImpl(0x10cc290); }
    }
}
