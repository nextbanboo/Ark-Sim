using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyModifyMaxProfessionBuffCnt : ActionNode
    {
        public ActionTargetType _sourceType;
        public int _addValue;
        public bool _resetToDefault;

        public override SourceType allowedSource
        {
            [Rva(0x11aa320)] get { return SourceType.ALL; }
        }
        [Rva(0x11aa070)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11aa070); }
        [Rva(0x11aa2b0)] public LegionModeOnlyModifyMaxProfessionBuffCnt() { throw new NoImpl(0x11aa2b0); }
    }
}
