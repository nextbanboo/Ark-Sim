using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBuffExistingTimeIntoBlackboard : ActionNode
    {
        public string _extraDurationKey;

        public override SourceType allowedSource
        {
            [Rva(0x10df9f0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10df8d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10df8d0); }
        [Rva(0x10df990)] public AssignBuffExistingTimeIntoBlackboard() { throw new NoImpl(0x10df990); }
    }
}
