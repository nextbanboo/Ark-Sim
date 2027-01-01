using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckRemainTime : ActionNode
    {
        public float _checkRemainTime;

        public override SourceType allowedSource
        {
            [Rva(0x11f79f0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11f7870)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f7870); }
        [Rva(0x11f7980)] public CheckRemainTime() { throw new NoImpl(0x11f7980); }
    }
}
