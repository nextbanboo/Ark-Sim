using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddFunnelAbilityActiveCnt : ActionNode
    {
        public ActionTargetType _source;
        public string[] _abilityNames;
        public int _addCnt;

        public override SourceType allowedSource
        {
            [Rva(0x121da10)] get { return SourceType.ALL; }
        }
        [Rva(0x121d3f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121d3f0); }
        [Rva(0x121d9a0)] public AddFunnelAbilityActiveCnt() { throw new NoImpl(0x121d9a0); }
    }
}
