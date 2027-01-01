using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class YmgpckTouchTargetGainScoreOrGrade : ActionNode
    {
        public string _envSysKey;
        public ActionTargetType _targetType;
        public GainType _gainType;
        public float _effectTime;
        public string _hitCountKey;

        public bool isGainScore
        {
            [Rva(0x10c2ee0)] get { return _gainType == Nodes.YmgpckTouchTargetGainScoreOrGrade.GainType.SCORE; }
        }
        public bool isGainGrade
        {
            [Rva(0x10c2e80)] get { return _gainType == Nodes.YmgpckTouchTargetGainScoreOrGrade.GainType.GRADE; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x10c2e20)] get { return SourceType.ALL; }
        }
        [Rva(0x10c2b70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c2b70); }
        [Rva(0x10c2d60)] public YmgpckTouchTargetGainScoreOrGrade() { throw new NoImpl(0x10c2d60); }

        public enum GainType
        {
            SCORE = 0,
            GRADE = 1,
        }
    }
}
