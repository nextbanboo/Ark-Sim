using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAttributeDefaultValueToBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public float _maxHpValue;
        public float _atkValue;
        public float _defValue;
        public float _attackSpeedValue;
        public float _magicResistanceValue;
        public int _blockCnt;

        public override SourceType allowedSource
        {
            [Rva(0x1253e10)] get { return SourceType.ALL; }
        }
        [Rva(0x1253ad0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1253ad0); }
        [Rva(0x1253da0)] public AssignAttributeDefaultValueToBlackboard() { throw new NoImpl(0x1253da0); }
    }
}
