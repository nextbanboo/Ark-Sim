using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IgnoreAllButMoveCp : ActionNode
    {
        public ActionTargetType _ownerType;
        public bool _ignore;

        public override SourceType allowedSource
        {
            [Rva(0x12730d0)] get { return SourceType.ALL; }
        }
        [Rva(0x1272ea0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1272ea0); }
        [Rva(0x1273060)] public IgnoreAllButMoveCp() { throw new NoImpl(0x1273060); }
    }
}
