using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyClearProfessionLevel : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11a48e0)] get { return SourceType.ALL; }
        }
        [Rva(0x11a4680)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a4680); }
        [Rva(0x11a4870)] public LegionModeOnlyClearProfessionLevel() { throw new NoImpl(0x11a4870); }
    }
}
