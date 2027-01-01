using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchSkillRangeIdModeIndex : ActionNode
    {
        public ActionTargetType _targetType;
        public int _mode;

        public override SourceType allowedSource
        {
            [Rva(0x11f04d0)] get { return SourceType.ALL; }
        }
        [Rva(0x11f02b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f02b0); }
        [Rva(0x11f0460)] public SwitchSkillRangeIdModeIndex() { throw new NoImpl(0x11f0460); }
    }
}
