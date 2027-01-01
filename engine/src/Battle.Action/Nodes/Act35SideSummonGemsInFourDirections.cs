using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act35SideSummonGemsInFourDirections : ActionNode
    {
        public string _envSystemKey;
        public ActionTargetType _targetType;
        public Act35SideBattleManager.GemsType _gemsType;

        public override SourceType allowedSource
        {
            [Rva(0x10b0bd0)] get { return SourceType.ALL; }
        }
        [Rva(0x10b0960)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b0960); }
        [Rva(0x10b0b30)] public Act35SideSummonGemsInFourDirections() { throw new NoImpl(0x10b0b30); }
    }
}
