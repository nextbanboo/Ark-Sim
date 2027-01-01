using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessCheckPosition : ActionNode
    {
        public ActionTargetType _target;
        public bool _checkPlayerIndex;

        public override SourceType allowedSource
        {
            [Rva(0x10ce600)] get { return SourceType.ALL; }
        }
        [Rva(0x10ce370)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ce370); }
        [Rva(0x10ce5a0)] public AutoChessCheckPosition() { throw new NoImpl(0x10ce5a0); }
    }
}
