using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckAndBlockBuffByAbnormalFlags : ActionNode
    {
        public List<AbnormalFlag> _abnormalFlags;

        public override SourceType allowedSource
        {
            [Rva(0x1156220)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1156010)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1156010); }
        [Rva(0x11561c0)] public CheckAndBlockBuffByAbnormalFlags() { throw new NoImpl(0x11561c0); }
    }
}
