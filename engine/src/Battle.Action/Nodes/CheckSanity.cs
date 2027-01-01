using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckSanity : ActionNode
    {
        public int _value;
        public string _valueKey;
        public CompareType _compareType;

        public override SourceType allowedSource
        {
            [Rva(0x11c7e10)] get { return SourceType.ALL; }
        }
        [Rva(0x11c7bc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c7bc0); }
        [Rva(0x11c7d80)] public CheckSanity() { throw new NoImpl(0x11c7d80); }
    }
}
