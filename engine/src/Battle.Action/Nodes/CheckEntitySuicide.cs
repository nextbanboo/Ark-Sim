using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEntitySuicide : ActionNode
    {
        public ActionTargetType _entity;

        public override SourceType allowedSource
        {
            [Rva(0x12237e0)] get { return SourceType.ALL; }
        }
        [Rva(0x1223680)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1223680); }
        [Rva(0x1223770)] public CheckEntitySuicide() { throw new NoImpl(0x1223770); }
    }
}
