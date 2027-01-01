using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterLifePoint : ActionNode
    {
        public CompareType _compareType;
        public int _lifePoint;

        public override SourceType allowedSource
        {
            [Rva(0x11fe1a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11fe010)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fe010); }
        [Rva(0x11fe140)] public FilterLifePoint() { throw new NoImpl(0x11fe140); }
    }
}
