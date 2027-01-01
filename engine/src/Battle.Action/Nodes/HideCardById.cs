using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HideCardById : ActionNode
    {
        public string _hiddenReason;
        public bool _force;

        public override SourceType allowedSource
        {
            [Rva(0x1115bd0)] get { return SourceType.ALL; }
        }
        [Rva(0x1115a10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1115a10); }
        [Rva(0x1115b70)] public HideCardById() { throw new NoImpl(0x1115b70); }
    }
}
