using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AdjustFootballHeightBySpeed : ActionNode
    {
        public ActionTargetType _targetType;
        public float _duration;
        public string _durationKey;
        public float _minSpeed;
        public string _minSpeedKey;
        public float _maxSpeed;
        public string _maxSpeedKey;
        public float _maxHeight;
        public string _maxHeightKey;
        public string _assignHeightToBB;

        public override SourceType allowedSource
        {
            [Rva(0x117f240)] get { return SourceType.ALL; }
        }
        [Rva(0x117ec50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117ec50); }
        [Rva(0x117f130)] public AdjustFootballHeightBySpeed() { throw new NoImpl(0x117f130); }
    }
}
