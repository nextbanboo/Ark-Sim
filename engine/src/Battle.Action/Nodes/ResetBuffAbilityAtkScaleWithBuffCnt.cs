using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ResetBuffAbilityAtkScaleWithBuffCnt : ActionNode
    {
        public ActionTargetType _targetType;
        public string _defaultValue;
        public string _factorValue;
        public string _buffKey;
        public bool _overwriteAtkScale;
        public bool _checkBuffSource;
        public ActionTargetType _buffSourceType;

        public override SourceType allowedSource
        {
            [Rva(0x117aa00)] get { return SourceType.ALL; }
        }
        [Rva(0x117a6a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117a6a0); }
        [Rva(0x117a990)] public ResetBuffAbilityAtkScaleWithBuffCnt() { throw new NoImpl(0x117a990); }
    }
}
