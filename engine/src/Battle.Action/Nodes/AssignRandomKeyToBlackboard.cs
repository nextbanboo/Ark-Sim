using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignRandomKeyToBlackboard : ActionNode
    {
        public string _targetBB;
        public List<string> _keys;

        public override SourceType allowedSource
        {
            [Rva(0x10e77c0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e7340)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e7340); }
        [Rva(0x10e7700)] public AssignRandomKeyToBlackboard() { throw new NoImpl(0x10e7700); }
    }
}
