using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckGlobalBuffExistByKey : ActionNode
    {
        public string _globalBuffKey;

        public override SourceType allowedSource
        {
            [Rva(0x11c7b60)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11c79e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c79e0); }
        [Rva(0x11c7b00)] public CheckGlobalBuffExistByKey() { throw new NoImpl(0x11c7b00); }
    }
}
