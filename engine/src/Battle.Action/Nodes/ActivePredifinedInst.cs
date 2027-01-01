using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ActivePredifinedInst : ActionNode
    {
        public string _instAlias;
        public string _hiddenCardKey;

        public override SourceType allowedSource
        {
            [Rva(0x12696b0)] get { return SourceType.ALL; }
        }
        [Rva(0x12694e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12694e0); }
        [Rva(0x1269620)] public ActivePredifinedInst() { throw new NoImpl(0x1269620); }
    }
}
