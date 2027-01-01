using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideChargePrintingProgress : ActionNode
    {
        public float _chargeValue;

        public override SourceType allowedSource
        {
            [Rva(0x10bc5d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10bc3c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bc3c0); }
        [Rva(0x10bc560)] public Act49sideChargePrintingProgress() { throw new NoImpl(0x10bc560); }
    }
}
