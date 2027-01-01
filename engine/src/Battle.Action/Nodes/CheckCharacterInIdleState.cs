using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharacterInIdleState : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x1221310)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1221140)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1221140); }
        [Rva(0x12212a0)] public CheckCharacterInIdleState() { throw new NoImpl(0x12212a0); }
    }
}
