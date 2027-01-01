using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByStormDirectionValue : ActionNode
    {
        public int _valueToCompare;
        public string _anotherKeyToCompare;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x11c9ab0)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x11c9b10)] get { throw new NoImpl(0x11c9b10); }
        }
        [Rva(0x11c9810)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c9810); }
        [Rva(0x11c9a50)] public FilterByStormDirectionValue() { throw new NoImpl(0x11c9a50); }
    }
}
