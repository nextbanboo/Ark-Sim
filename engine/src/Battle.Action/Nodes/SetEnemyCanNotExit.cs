using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetEnemyCanNotExit : ActionNode
    {
        public ActionTargetType _target;
        public bool _canNotExit;

        public override SourceType allowedSource
        {
            [Rva(0x127bcb0)] get { return SourceType.ALL; }
        }
        [Rva(0x127baf0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127baf0); }
        [Rva(0x127bc50)] public SetEnemyCanNotExit() { throw new NoImpl(0x127bc50); }
    }
}
