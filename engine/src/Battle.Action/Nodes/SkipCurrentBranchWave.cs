using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SkipCurrentBranchWave : ActionNode
    {
        public bool _skipBranchWave;

        public override SourceType allowedSource
        {
            [Rva(0x1166020)] get { return SourceType.ALL; }
        }
        [Rva(0x1165ee0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1165ee0); }
        [Rva(0x1165fc0)] public SkipCurrentBranchWave() { throw new NoImpl(0x1165fc0); }
    }
}
