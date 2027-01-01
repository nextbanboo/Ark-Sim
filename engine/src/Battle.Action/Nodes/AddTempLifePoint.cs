using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddTempLifePoint : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11059d0)] get { return SourceType.ALL; }
        }
        [Rva(0x11057f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11057f0); }
        [Rva(0x1105960)] public AddTempLifePoint() { throw new NoImpl(0x1105960); }
    }
}
