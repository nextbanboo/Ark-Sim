using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterGameMode : ActionNode
    {
        public GameModeMeta.GameModeType _gameModeType;

        public override SourceType allowedSource
        {
            [Rva(0x119cb40)] get { return SourceType.ALL; }
        }
        [Rva(0x119ca10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119ca10); }
        [Rva(0x119cae0)] public FilterGameMode() { throw new NoImpl(0x119cae0); }
    }
}
