using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckMainBuffId : ActionNode
    {
        public string _idToFilter;

        public override SourceType allowedSource
        {
            [Rva(0x12143a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1214290)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.mainBuff;return b!=null && string.Equals(b.key,_idToFilter); }
        [Rva(0x1214340)] public CheckMainBuffId() { throw new NoImpl(0x1214340); }
    }
}
