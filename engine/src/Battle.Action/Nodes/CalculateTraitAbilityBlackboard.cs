using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CalculateTraitAbilityBlackboard : ActionNode
    {
        public string _addBlackboardKey;
        public bool _useTraitBBToAdd;
        public bool _isSub;
        public string _fromBlackboardKey;
        public string _targetBlackboardKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10eacc0)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10ead20)] get { throw new NoImpl(0x10ead20); }
        }
        [Rva(0x10ea9a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ea9a0); }
        [Rva(0x10eac60)] public CalculateTraitAbilityBlackboard() { throw new NoImpl(0x10eac60); }
    }
}
