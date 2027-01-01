using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleTrapSwitchModeWithFourDirRule : ActionNode
    {
        public ActionTargetType _sourcePosType;
        public ActionTargetType _targetPosType;
        public string[] _upgradeTags;
        public int[] _modeIndices;

        public override SourceType allowedSource
        {
            [Rva(0x1190660)] get { return SourceType.ALL; }
        }
        [Rva(0x118fff0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118fff0); }
        [Rva(0x11905f0)] public HalfIdleTrapSwitchModeWithFourDirRule() { throw new NoImpl(0x11905f0); }
    }
}
