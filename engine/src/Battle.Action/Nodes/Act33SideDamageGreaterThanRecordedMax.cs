using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act33SideDamageGreaterThanRecordedMax : ActionNode
    {
        public float _eps;

        public override SourceType allowedSource
        {
            [Rva(0x1197820)] get { return SourceType.ALL; }
        }
        [Rva(0x11975c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11975c0); }
        [Rva(0x11977b0)] public Act33SideDamageGreaterThanRecordedMax() { throw new NoImpl(0x11977b0); }
    }
}
