using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class WriteBossrushWaveCntToBlackboard : ActionNode
    {
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11054a0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11052f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11052f0); }
        [Rva(0x1105440)] public WriteBossrushWaveCntToBlackboard() { throw new NoImpl(0x1105440); }
    }
}
