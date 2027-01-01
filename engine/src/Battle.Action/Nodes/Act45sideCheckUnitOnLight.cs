using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act45sideCheckUnitOnLight : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x10b4b80)] get { return SourceType.ALL; }
        }
        [Rva(0x10b4940)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b4940); }
        [Rva(0x10b4b10)] public Act45sideCheckUnitOnLight() { throw new NoImpl(0x10b4b10); }
    }
}
