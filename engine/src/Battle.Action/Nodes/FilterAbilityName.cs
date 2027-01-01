using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterAbilityName : ActionNode
    {
        public string _abilityName;
        public bool _useSearchName;

        public override SourceType allowedSource
        {
            [Rva(0x11fbca0)] get { return SourceType.ALL; }
        }
        [Rva(0x11fbb40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fbb40); }
        [Rva(0x11fbc40)] public FilterAbilityName() { throw new NoImpl(0x11fbc40); }
    }
}
