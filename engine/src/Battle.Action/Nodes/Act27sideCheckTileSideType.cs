using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act27sideCheckTileSideType : ActionNode
    {
        public string _rowKey;
        public string _colKey;
        public string _envKey;
        public Act27SideBattleManager.MechanismSideType _sideType;
        public bool _blacklistAsNone;

        public override SourceType allowedSource
        {
            [Rva(0x1093f90)] get { return SourceType.ALL; }
        }
        [Rva(0x1093c70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1093c70); }
        [Rva(0x1093e60)] public Act27sideCheckTileSideType() { throw new NoImpl(0x1093e60); }
    }
}
