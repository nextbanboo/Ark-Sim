using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyModifyCharLevelDefaultAddCnt : ActionNode
    {
        public ActionTargetType _sourceType;
        public int _addValue;
        public string _addKey;
        public bool _resetToDefault;

        public override SourceType allowedSource
        {
            [Rva(0x11a9840)] get { return SourceType.ALL; }
        }
        [Rva(0x11a9580)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a9580); }
        [Rva(0x11a97b0)] public LegionModeOnlyModifyCharLevelDefaultAddCnt() { throw new NoImpl(0x11a97b0); }
    }
}
