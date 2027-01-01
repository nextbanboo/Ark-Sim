using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class StartTimeline : ActionNode
    {
        public string _timelineKey;
        public string m_blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x121c160)] get { return SourceType.ALL; }
        }
        [Rva(0x121bff0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121bff0); }
        [Rva(0x121c0d0)] public StartTimeline() { throw new NoImpl(0x121c0d0); }
    }
}
