using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckContainsEnvSystem : ActionNode
    {
        public string _envSysKey;

        public override SourceType allowedSource
        {
            [Rva(0x1221c30)] get { return SourceType.ALL; }
        }
        [Rva(0x1221ac0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1221ac0); }
        [Rva(0x1221ba0)] public CheckContainsEnvSystem() { throw new NoImpl(0x1221ba0); }
    }
}
