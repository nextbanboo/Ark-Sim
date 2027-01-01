using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act27sideAddTilesToEnemySideBlackList : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1093c10)] get { return SourceType.ALL; }
        }
        [Rva(0x1093860)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1093860); }
        [Rva(0x1093b60)] public Act27sideAddTilesToEnemySideBlackList() { throw new NoImpl(0x1093b60); }
    }
}
