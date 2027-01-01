using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckModifierContainsKey : ActionNode
    {
        public string _customKey;

        public override SourceType allowedSource
        {
            [Rva(0x11b04a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11b0380)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return snapshot.modifier.CheckCustomKey(_customKey); }
        [Rva(0x11b0440)] public CheckModifierContainsKey() { throw new NoImpl(0x11b0440); }
    }
}
