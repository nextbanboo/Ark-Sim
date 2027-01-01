using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByGridManhattanDistance : ActionNode
    {
        public string _firstGridRowKey;
        public string _firstGridColKey;
        public string _secondGridRowKey;
        public string _secondGridColKey;
        public CompareType _condType;
        public string _compareValueKey;
        public int _compareValue;

        public override SourceType allowedSource
        {
            [Rva(0x1287120)] get { return SourceType.ALL; }
        }
        [Rva(0x1286e70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1286e70); }
        [Rva(0x12870c0)] public FilterByGridManhattanDistance() { throw new NoImpl(0x12870c0); }
    }
}
