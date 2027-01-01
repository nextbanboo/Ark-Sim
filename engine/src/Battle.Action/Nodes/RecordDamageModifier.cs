using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RecordDamageModifier : ActionNode
    {
        public bool _filterModifierCancelled;
        public static System.Text.StringBuilder m_keyBuilder;

        public override SourceType allowedSource
        {
            [Rva(0x11c2f30)] get { return SourceType.ALL; }
        }
        [Rva(0x11c2be0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c2be0); }
        [Rva(0x11c2ed0)] public RecordDamageModifier() { throw new NoImpl(0x11c2ed0); }
    }
}
