using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerTileInRange : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _rangeId;
        public bool _isTriggerSpecificTiles;
        public string[] _tileKeys;

        public override SourceType allowedSource
        {
            [Rva(0x1206a80)] get { return SourceType.ALL; }
        }
        [Rva(0x1206720)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1206720); }
        [Rva(0x12069f0)] public TriggerTileInRange() { throw new NoImpl(0x12069f0); }
    }
}
