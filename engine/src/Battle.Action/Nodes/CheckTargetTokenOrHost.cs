using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTargetTokenOrHost : ActionNode
    {
        public ActionTargetType _hostType;
        public ActionTargetType _tokenType;

        public override SourceType allowedSource
        {
            [Rva(0x11f8810)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11f8580)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f8580); }
        [Rva(0x11f87a0)] public CheckTargetTokenOrHost() { throw new NoImpl(0x11f87a0); }
    }
}
