using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBlockedPlayersideInCooperate : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _source;

        public override SourceType allowedSource
        {
            [Rva(0x1156530)] get { return SourceType.ALL; }
        }
        [Rva(0x1156280)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1156280); }
        [Rva(0x11564d0)] public CheckBlockedPlayersideInCooperate() { throw new NoImpl(0x11564d0); }
    }
}
