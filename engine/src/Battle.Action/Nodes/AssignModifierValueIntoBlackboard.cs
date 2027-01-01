using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignModifierValueIntoBlackboard : ActionNode
    {
        public string _blackboardKey;
        public bool _filterModifierCancelled;

        public override SourceType allowedSource
        {
            [Rva(0x10e5e70)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10e5c40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e5c40); }
        [Rva(0x10e5e10)] public AssignModifierValueIntoBlackboard() { throw new NoImpl(0x10e5e10); }
    }
}
