using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddGameFinishBlockerByKey : ActionNode
    {
        public string _blockerKey;

        public override SourceType allowedSource
        {
            [Rva(0x12532a0)] get { return SourceType.ALL; }
        }
        [Rva(0x12530d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12530d0); }
        [Rva(0x1253210)] public AddGameFinishBlockerByKey() { throw new NoImpl(0x1253210); }
    }
}
