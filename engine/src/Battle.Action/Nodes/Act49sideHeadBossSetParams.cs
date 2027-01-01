using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideHeadBossSetParams : ActionNode
    {
        public ActionTargetType _targetType;
        public string _mainAttackAtkScaleKey;
        public string _dotAttackAtkScaleKey;
        public string _mainAttackEleAtkScaleKey;
        public string _dotAttackEleAtkScaleKey;
        public string _dotAttackDurationKey;
        public string _dotAttackTriggerIntervalKey;
        public string _doomCountDownKey;

        public override SourceType allowedSource
        {
            [Rva(0x10bd590)] get { return SourceType.ALL; }
        }
        [Rva(0x10bd020)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bd020); }
        [Rva(0x10bd410)] public Act49sideHeadBossSetParams() { throw new NoImpl(0x10bd410); }
    }
}
