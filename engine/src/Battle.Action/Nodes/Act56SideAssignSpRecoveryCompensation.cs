using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act56SideAssignSpRecoveryCompensation : Act56SideActionNodeBase
    {
        public override SourceType allowedSource
        {
            [Rva(0x10c7f80)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10c7e50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c7e50); }
        [Rva(0x10c7ee0)] public Act56SideAssignSpRecoveryCompensation() { throw new NoImpl(0x10c7ee0); }
    }
}
