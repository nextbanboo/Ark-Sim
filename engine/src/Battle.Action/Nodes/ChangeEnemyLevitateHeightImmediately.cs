using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ChangeEnemyLevitateHeightImmediately : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x126d3a0)] get { return SourceType.ALL; }
        }
        [Rva(0x126d1c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126d1c0); }
        [Rva(0x126d340)] public ChangeEnemyLevitateHeightImmediately() { throw new NoImpl(0x126d340); }
    }
}
