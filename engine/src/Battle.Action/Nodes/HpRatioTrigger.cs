using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HpRatioTrigger : ActionNode
    {
        public ActionTargetType _targetType;
        public CompareType _condType;
        public float _hpRatioEachTime;
        public bool _useMinHpRatio;
        public string _minHpKey;

        public bool useMinHpRatio
        {
            [Rva(0x1200ef0)] get { return _useMinHpRatio; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1200e90)] get { return SourceType.ALL; }
        }
        [Rva(0x1200a10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1200a10); }
        [Rva(0x1200e30)] public HpRatioTrigger() { throw new NoImpl(0x1200e30); }
    }
}
