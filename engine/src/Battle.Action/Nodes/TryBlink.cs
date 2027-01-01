using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TryBlink : ActionNode
    {
        public bool _onlyBlinkWhenFtbStop;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1196320)] get { return SourceType.ALL; }
        }
        [Rva(0x1195ea0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1195ea0); }
        [Rva(0x11962b0)] public TryBlink() { throw new NoImpl(0x11962b0); }
    }
}
