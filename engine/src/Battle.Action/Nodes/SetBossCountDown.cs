using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetBossCountDown : ActionNode
    {
        public float _cdValue;
        public string _cdBBKey;

        public override SourceType allowedSource
        {
            [Rva(0x1165780)] get { return SourceType.ALL; }
        }
        [Rva(0x1165600)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1165600); }
        [Rva(0x1165710)] public SetBossCountDown() { throw new NoImpl(0x1165710); }
    }
}
