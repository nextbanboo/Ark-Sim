using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignRandomBBKeyToBB : ActionNode
    {
        public string _blackboardKey;
        public float _maxValue;

        public override SourceType allowedSource
        {
            [Rva(0x10f2440)] get { return SourceType.ALL; }
        }
        [Rva(0x10f20a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f20a0); }
        [Rva(0x10f23b0)] public AssignRandomBBKeyToBB() { throw new NoImpl(0x10f23b0); }
    }
}
