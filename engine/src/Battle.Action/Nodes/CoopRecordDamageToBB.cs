using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CoopRecordDamageToBB : ActionNode
    {
        public bool _filterModifierCancelled;
        public string _recordKey;

        public override SourceType allowedSource
        {
            [Rva(0x11592d0)] get { return SourceType.ALL; }
        }
        [Rva(0x1159110)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1159110); }
        [Rva(0x1159240)] public CoopRecordDamageToBB() { throw new NoImpl(0x1159240); }
    }
}
