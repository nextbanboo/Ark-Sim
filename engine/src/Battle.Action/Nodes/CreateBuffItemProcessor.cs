using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffItemProcessor : ActionNode
    {
        public Torappu.Battle.SandboxV3.ItemChangeReason _reason;
        public bool _notFilterTarget;
        public bool _dice;
        public float _diceProb;

        public override SourceType allowedSource
        {
            [Rva(0x11de7c0)] get { return SourceType.ALL; }
        }
        [Rva(0x11de5e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11de5e0); }
        [Rva(0x11de760)] public CreateBuffItemProcessor() { throw new NoImpl(0x11de760); }
    }
}
