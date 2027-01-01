using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyTileBlackboard : ActionNode
    {
        public bool _useTargetRoottile;
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public float _value;
        public string _valueKey;
        public bool _assignStrValue;
        public string _valueStr;

        public override SourceType allowedSource
        {
            [Rva(0x12029c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1202790)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1202790); }
        [Rva(0x1202950)] public ModifyTileBlackboard() { throw new NoImpl(0x1202950); }
    }
}
