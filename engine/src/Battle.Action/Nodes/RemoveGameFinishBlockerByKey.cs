using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RemoveGameFinishBlockerByKey : ActionNode
    {
        public string _blockerKey;

        public override SourceType allowedSource
        {
            [Rva(0x12785c0)] get { return SourceType.ALL; }
        }
        [Rva(0x12783f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12783f0); }
        [Rva(0x1278530)] public RemoveGameFinishBlockerByKey() { throw new NoImpl(0x1278530); }
    }
}
