using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RistarMove : ActionNode
    {
        public bool _isAllyTrigger;
        public List<string> _tileKeyList;

        public override SourceType allowedSource
        {
            [Rva(0x11acf40)] get { return SourceType.ALL; }
        }
        [Rva(0x11ac970)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ac970); }
        [Rva(0x11acee0)] public RistarMove() { throw new NoImpl(0x11acee0); }
    }
}
