using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GameCityIsResting : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1187330)] get { return SourceType.ALL; }
        }
        [Rva(0x1187190)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1187190); }
        [Rva(0x11872d0)] public GameCityIsResting() { throw new NoImpl(0x11872d0); }
    }
}
