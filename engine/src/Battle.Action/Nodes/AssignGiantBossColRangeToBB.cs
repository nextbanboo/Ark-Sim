using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignGiantBossColRangeToBB : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _minColKey;
        public string _maxColKey;

        public override SourceType allowedSource
        {
            [Rva(0x1207eb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1207b20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1207b20); }
        [Rva(0x1207df0)] public AssignGiantBossColRangeToBB() { throw new NoImpl(0x1207df0); }
    }
}
