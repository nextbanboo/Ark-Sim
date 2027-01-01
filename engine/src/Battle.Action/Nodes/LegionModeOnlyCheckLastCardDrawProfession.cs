using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyCheckLastCardDrawProfession : ActionNode
    {
        public ProfessionCategory _professionCategory;

        public Torappu.Battle.GameMode.GameModeFactory.LegionGameMode legionMode
        {
            [Rva(0x11a42b0)] get { throw new NoImpl(0x11a42b0); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11a4250)] get { return SourceType.ALL; }
        }
        [Rva(0x11a4110)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a4110); }
        [Rva(0x11a41f0)] public LegionModeOnlyCheckLastCardDrawProfession() { throw new NoImpl(0x11a41f0); }
    }
}
