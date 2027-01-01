using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RaiseDialogue : ActionNode
    {
        public bool _isAppearDialog;
        public bool _doNotCheckSource;

        public override SourceType allowedSource
        {
            [Rva(0x10db5f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10db350)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10db350); }
        [Rva(0x10db590)] public RaiseDialogue() { throw new NoImpl(0x10db590); }
    }
}
