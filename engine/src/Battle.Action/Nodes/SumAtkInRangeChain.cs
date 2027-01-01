using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SumAtkInRangeChain : ActionNode
    {
        public ActionTargetType _targetType;
        public string _abilityName;
        public string _trackBuffKey;
        public string _outputKey;

        public override SourceType allowedSource
        {
            [Rva(0x12678f0)] get { return SourceType.ALL; }
        }
        [Rva(0x1266d60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1266d60); }
        [Rva(0x1267820)] public SumAtkInRangeChain() { throw new NoImpl(0x1267820); }
    }
}
