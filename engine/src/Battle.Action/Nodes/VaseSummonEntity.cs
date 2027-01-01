using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class VaseSummonEntity : ActionNode
    {
        public ActionTargetType _source;

        public override SourceType allowedSource
        {
            [Rva(0x1206f30)] get { return SourceType.ALL; }
        }
        [Rva(0x1206cd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1206cd0); }
        [Rva(0x1206ec0)] public VaseSummonEntity() { throw new NoImpl(0x1206ec0); }
    }
}
