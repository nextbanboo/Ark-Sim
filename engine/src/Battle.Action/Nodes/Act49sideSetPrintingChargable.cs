using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideSetPrintingChargable : ActionNode
    {
        public bool _setActive;

        public override SourceType allowedSource
        {
            [Rva(0x10be1a0)] get { return SourceType.ALL; }
        }
        [Rva(0x10bdfa0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bdfa0); }
        [Rva(0x10be140)] public Act49sideSetPrintingChargable() { throw new NoImpl(0x10be140); }
    }
}
