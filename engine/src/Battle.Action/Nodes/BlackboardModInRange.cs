using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class BlackboardModInRange : ActionNode
    {
        public string _inputKey;
        public int _range;
        public string _rangeKey;
        public string _outputKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e9f90)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10e9ff0)] get { throw new NoImpl(0x10e9ff0); }
        }
        [Rva(0x10e9de0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e9de0); }
        [Rva(0x10e9f30)] public BlackboardModInRange() { throw new NoImpl(0x10e9f30); }
    }
}
