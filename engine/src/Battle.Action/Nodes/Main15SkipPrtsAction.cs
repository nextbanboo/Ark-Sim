using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Main15SkipPrtsAction : ActionNode
    {
        public Mainline15PrtsManager.PrtsActionType _actionType;

        public override SourceType allowedSource
        {
            [Rva(0x11beed0)] get { return SourceType.ALL; }
        }
        [Rva(0x11becd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11becd0); }
        [Rva(0x11bee70)] public Main15SkipPrtsAction() { throw new NoImpl(0x11bee70); }
    }
}
