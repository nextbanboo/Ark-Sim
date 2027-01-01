using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act27sideModifyTileCachedSideType : ActionNode
    {
        public ActionTargetType _sourceType;
        public bool _useRangeId;
        public bool _useTileInSnapShot;
        public Act27SideBattleManager.MechanismSideType _sideType;

        public override SourceType allowedSource
        {
            [Rva(0x1094460)] get { return SourceType.ALL; }
        }
        [Rva(0x1093ff0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1093ff0); }
        [Rva(0x10943b0)] public Act27sideModifyTileCachedSideType() { throw new NoImpl(0x10943b0); }
    }
}
