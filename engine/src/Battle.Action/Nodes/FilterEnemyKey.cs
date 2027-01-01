using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterEnemyKey : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x119c9b0)] get { return SourceType.ALL; }
        }
        [Rva(0x119c7c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119c7c0); }
        [Rva(0x119c940)] public FilterEnemyKey() { throw new NoImpl(0x119c940); }
    }
}
