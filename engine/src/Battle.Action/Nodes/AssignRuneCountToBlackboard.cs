using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignRuneCountToBlackboard : ActionNode
    {
        public string _key;
        public string _runeKey;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e85a0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e80f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e80f0); }
        [Rva(0x10e84d0)] public AssignRuneCountToBlackboard() { throw new NoImpl(0x10e84d0); }
    }
}
