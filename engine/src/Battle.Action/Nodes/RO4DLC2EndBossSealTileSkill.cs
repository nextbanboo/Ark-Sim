using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RO4DLC2EndBossSealTileSkill : ActionNode
    {
        public string _evnSysKey;

        public override SourceType allowedSource
        {
            [Rva(0x128b090)] get { return SourceType.ALL; }
        }
        [Rva(0x128aec0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x128aec0); }
        [Rva(0x128b000)] public RO4DLC2EndBossSealTileSkill() { throw new NoImpl(0x128b000); }
    }
}
