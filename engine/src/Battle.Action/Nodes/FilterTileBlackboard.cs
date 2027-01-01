using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterTileBlackboard : ActionNode
    {
        public bool _useTargetRoottile;
        public bool _useTargetOldTile;
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public int _valueToCompare;
        public string _anotherKeyToCompare;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x1218800)] get { return SourceType.ALL; }
        }
        [Rva(0x12184c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12184c0); }
        [Rva(0x12187a0)] public FilterTileBlackboard() { throw new NoImpl(0x12187a0); }
    }
}
