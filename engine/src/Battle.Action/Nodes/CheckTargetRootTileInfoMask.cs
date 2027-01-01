using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTargetRootTileInfoMask : ActionNode
    {
        public ActionTargetType _targetType;
        public TileInfoMask _infoMask;

        public override SourceType allowedSource
        {
            [Rva(0x1225ca0)] get { return SourceType.ALL; }
        }
        [Rva(0x1225ad0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1225ad0); }
        [Rva(0x1225c40)] public CheckTargetRootTileInfoMask() { throw new NoImpl(0x1225c40); }
    }
}
