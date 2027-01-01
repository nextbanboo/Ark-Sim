using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTileCntInAttackRange : ActionNode
    {
        public CompareType _condType;
        public bool _ignoreContainsCharacter;
        public ActionTargetType m_sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1227400)] get { return SourceType.ALL; }
        }
        [Rva(0x1226fd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1226fd0); }
        [Rva(0x12272a0)] public bool _ContainsKey(Tile tile, string key) { throw new NoImpl(0x12272a0); }
        [Rva(0x1227390)] public CheckTileCntInAttackRange() { throw new NoImpl(0x1227390); }
    }
}
