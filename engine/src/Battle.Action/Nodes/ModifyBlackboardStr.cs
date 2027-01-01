using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyBlackboardStr : ActionNode
    {
        public string _blackboardKeys;
        public string _fromBlackboardKeys;
        public string _value;
        public bool _checkFromBlackboardValue;

        public override SourceType allowedSource
        {
            [Rva(0x1262520)] get { return SourceType.ALL; }
        }
        [Rva(0x1262390)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1262390); }
        [Rva(0x12624c0)] public ModifyBlackboardStr() { throw new NoImpl(0x12624c0); }
    }
}
