using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBlackboardContainsKey : ActionNode
    {
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11f4b80)] get { return SourceType.ALL; }
        }
        [Rva(0x11f4a80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f4a80); }
        [Rva(0x11f4b20)] public CheckBlackboardContainsKey() { throw new NoImpl(0x11f4b20); }
    }
}
