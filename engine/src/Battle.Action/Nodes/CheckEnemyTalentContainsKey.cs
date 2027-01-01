using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyTalentContainsKey : ActionNode
    {
        public ActionTargetType _source;
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x11c7980)] get { return SourceType.ALL; }
        }
        [Rva(0x11c7780)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c7780); }
        [Rva(0x11c7910)] public CheckEnemyTalentContainsKey() { throw new NoImpl(0x11c7910); }
    }
}
