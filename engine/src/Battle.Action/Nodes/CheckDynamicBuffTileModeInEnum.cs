using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckDynamicBuffTileModeInEnum : ActionNode
    {
        public int[] _modes;
        public bool _exclude;

        public override SourceType allowedSource
        {
            [Rva(0x11ddbc0)] get { return SourceType.ALL; }
        }
        [Rva(0x11dd9a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11dd9a0); }
        [Rva(0x11ddb60)] public CheckDynamicBuffTileModeInEnum() { throw new NoImpl(0x11ddb60); }
    }
}
