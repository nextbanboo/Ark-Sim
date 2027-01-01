using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Main15TryNextPrtsAction : ActionNode
    {
        public bool _doNextWhenSuccess;
        public bool _forceNext;

        public override SourceType allowedSource
        {
            [Rva(0x11bf130)] get { return SourceType.ALL; }
        }
        [Rva(0x11bef30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bef30); }
        [Rva(0x11bf0d0)] public Main15TryNextPrtsAction() { throw new NoImpl(0x11bf0d0); }
    }
}
