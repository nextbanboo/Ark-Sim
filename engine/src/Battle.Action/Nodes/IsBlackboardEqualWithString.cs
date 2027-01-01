using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsBlackboardEqualWithString : ActionNode
    {
        public string _var;
        public string _compareValue;
        public string _compareBBKey;
        public bool _useBuffBlackboard;
        public string _buffKey;

        public override SourceType allowedSource
        {
            [Rva(0x10ec1e0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ebf90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ebf90); }
        [Rva(0x10ec150)] public IsBlackboardEqualWithString() { throw new NoImpl(0x10ec150); }
    }
}
