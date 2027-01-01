using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharacterInBornState : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x12210e0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1220f10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1220f10); }
        [Rva(0x1221070)] public CheckCharacterInBornState() { throw new NoImpl(0x1221070); }
    }
}
