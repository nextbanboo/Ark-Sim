using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossLevelCheckPartSealed : ActionNode
    {
        public string _partName;
        public string _partNameKey;

        public override SourceType allowedSource
        {
            [Rva(0x10b9380)] get { return SourceType.ALL; }
        }
        [Rva(0x10b9110)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b9110); }
        [Rva(0x10b92d0)] public Act49sideBossLevelCheckPartSealed() { throw new NoImpl(0x10b92d0); }
    }
}
