using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act52SideIsInAlchemyArea : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10c0ed0)] get { return SourceType.ALL; }
        }
        [Rva(0x10c0ce0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c0ce0); }
        [Rva(0x10c0e60)] public Act52SideIsInAlchemyArea() { throw new NoImpl(0x10c0e60); }
    }
}
