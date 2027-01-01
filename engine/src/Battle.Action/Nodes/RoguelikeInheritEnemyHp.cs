using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeInheritEnemyHp : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11ce9f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11ce550)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ce550); }
        [Rva(0x11ce980)] public RoguelikeInheritEnemyHp() { throw new NoImpl(0x11ce980); }
    }
}
