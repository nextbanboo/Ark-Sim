using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ConsumeTimeline : ActionNode
    {
        public string _timelineKey;
        public string m_blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x1215cc0)] get { return SourceType.ALL; }
        }
        [Rva(0x1215b40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1215b40); }
        [Rva(0x1215c30)] public ConsumeTimeline() { throw new NoImpl(0x1215c30); }
    }
}
