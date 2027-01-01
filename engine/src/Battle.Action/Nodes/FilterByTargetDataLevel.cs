using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByTargetDataLevel : ActionNode
    {
        public ActionTargetType _target;
        public CompareType _condType;
        public int _level;

        public override SourceType allowedSource
        {
            [Rva(0x122b4f0)] get { return SourceType.ALL; }
        }
        [Rva(0x122b280)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122b280); }
        [Rva(0x122b490)] public FilterByTargetDataLevel() { throw new NoImpl(0x122b490); }
    }
}
