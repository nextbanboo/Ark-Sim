using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTargetInRange : ActionNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _soureceType;
        public string _rangeId;
        public bool _autoRange;
        public bool _checkRadius;
        public float _rangeRadius;
        public bool _customDirection;
        public int _direction;
        public string _directionKey;

        public override SourceType allowedSource
        {
            [Rva(0x1225410)] get { return SourceType.ALL; }
        }
        [Rva(0x1225010)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1225010); }
        [Rva(0x1225350)] public CheckTargetInRange() { throw new NoImpl(0x1225350); }
    }
}
