using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignModifierRealDeltaToBB : ActionNode
    {
        public Modifier.TargetType _modifierTargetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11af600)] get { return SourceType.ALL; }
        }
        [Rva(0x11af4a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11af4a0); }
        [Rva(0x11af5a0)] public AssignModifierRealDeltaToBB() { throw new NoImpl(0x11af5a0); }
    }
}
