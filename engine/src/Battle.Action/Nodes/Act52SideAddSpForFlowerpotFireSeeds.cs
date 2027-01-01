using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act52SideAddSpForFlowerpotFireSeeds : ActionNode
    {
        public ActionTargetType _targetType;
        public string _fireSeedCountKey;
        public string _spGainKey;
        public int _defaultSpGain;

        public override SourceType allowedSource
        {
            [Rva(0x10c0c80)] get { return SourceType.ALL; }
        }
        [Rva(0x10c0980)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c0980); }
        [Rva(0x10c0bc0)] public Act52SideAddSpForFlowerpotFireSeeds() { throw new NoImpl(0x10c0bc0); }
    }
}
