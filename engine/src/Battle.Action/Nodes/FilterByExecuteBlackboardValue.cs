using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByExecuteBlackboardValue : ActionNode
    {
        public string _blackboardKey;
        public int _valueToCompare;
        public string _anotherKeyToCompare;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x10ebab0)] get { return SourceType.ALL; }
        }
        [Rva(0x10eb8b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10eb8b0); }
        [Rva(0x10eba50)] public FilterByExecuteBlackboardValue() { throw new NoImpl(0x10eba50); }
    }
}
