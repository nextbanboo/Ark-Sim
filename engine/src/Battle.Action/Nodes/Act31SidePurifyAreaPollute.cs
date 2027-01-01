using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act31SidePurifyAreaPollute : ActionNode
    {
        public ActionTargetType _sourceType;
        public int _addPolluteV;

        public override SourceType allowedSource
        {
            [Rva(0x10ae1c0)] get { return SourceType.ALL; }
        }
        [Rva(0x10adf20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10adf20); }
        [Rva(0x10ae150)] public Act31SidePurifyAreaPollute() { throw new NoImpl(0x10ae150); }
    }
}
