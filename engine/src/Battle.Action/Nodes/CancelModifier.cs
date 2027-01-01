using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CancelModifier : ActionNode
    {
        public Modifier.CancelReason _reason;

        public override SourceType allowedSource
        {
            [Rva(0x11afad0)] get { return SourceType.ALL; }
        }
        [Rva(0x11af9b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { snapshot.modifier.Cancel(_reason);return true; }
        [Rva(0x11afa70)] public CancelModifier() { throw new NoImpl(0x11afa70); }
    }
}
