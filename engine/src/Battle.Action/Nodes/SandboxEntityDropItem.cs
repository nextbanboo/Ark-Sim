using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxEntityDropItem : ActionNode
    {
        public ActionTargetType _target;
        public Torappu.Battle.Sandbox.ResDropSourceType _type;

        public override SourceType allowedSource
        {
            [Rva(0x11d17f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d1660)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d1660); }
        [Rva(0x11d1790)] public SandboxEntityDropItem() { throw new NoImpl(0x11d1790); }
    }
}
