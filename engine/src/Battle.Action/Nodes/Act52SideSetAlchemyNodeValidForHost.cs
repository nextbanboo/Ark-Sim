using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act52SideSetAlchemyNodeValidForHost : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _valid;

        public override SourceType allowedSource
        {
            [Rva(0x10c5b70)] get { return SourceType.ALL; }
        }
        [Rva(0x10c5920)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c5920); }
        [Rva(0x10c5b00)] public Act52SideSetAlchemyNodeValidForHost() { throw new NoImpl(0x10c5b00); }
    }
}
