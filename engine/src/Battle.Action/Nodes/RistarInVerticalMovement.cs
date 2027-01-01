using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RistarInVerticalMovement : ActionNode
    {
        public ActionTargetType _source;
        public float _ignoredOffset;

        public override SourceType allowedSource
        {
            [Rva(0x11ac910)] get { return SourceType.ALL; }
        }
        [Rva(0x11ac610)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ac610); }
        [Rva(0x11ac8a0)] public RistarInVerticalMovement() { throw new NoImpl(0x11ac8a0); }
    }
}
