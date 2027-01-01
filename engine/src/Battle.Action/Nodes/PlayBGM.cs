using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class PlayBGM : ActionNode
    {
        public bool _needSourceStateRunning;

        public override SourceType allowedSource
        {
            [Rva(0x1263670)] get { return SourceType.ALL; }
        }
        [Rva(0x1263490)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1263490); }
        [Rva(0x1263610)] public PlayBGM() { throw new NoImpl(0x1263610); }
    }
}
