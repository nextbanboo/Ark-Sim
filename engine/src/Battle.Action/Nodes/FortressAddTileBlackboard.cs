using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FortressAddTileBlackboard : ActionNode
    {
        public string _blackboardKey;
        public bool _clearBlackboard;

        public override SourceType allowedSource
        {
            [Rva(0x1160950)] get { return SourceType.ALL; }
        }
        [Rva(0x11605c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11605c0); }
        [Rva(0x11608c0)] public FortressAddTileBlackboard() { throw new NoImpl(0x11608c0); }
    }
}
