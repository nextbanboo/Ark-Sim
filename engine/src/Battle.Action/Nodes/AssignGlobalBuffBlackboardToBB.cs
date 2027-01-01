using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignGlobalBuffBlackboardToBB : ActionNode
    {
        public string _globalBuffKey;
        public string _globalBuffBlackboardKey;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f1a70)] get { return SourceType.ALL; }
        }
        [Rva(0x10f1860)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f1860); }
        [Rva(0x10f1a10)] public AssignGlobalBuffBlackboardToBB() { throw new NoImpl(0x10f1a10); }
    }
}
