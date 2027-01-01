using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeCheckZoneType : ActionNode
    {
        public PlayerRoguelikeZoneType _zoneType;

        public override SourceType allowedSource
        {
            [Rva(0x11cd2b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11cd0c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cd0c0); }
        [Rva(0x11cd250)] public RoguelikeCheckZoneType() { throw new NoImpl(0x11cd250); }
    }
}
