using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyCharacterOnRebornlike : ActionNode
    {
        public ActionTargetType _sourceType;
        public bool _inheritProfessionBuff;

        public override SourceType allowedSource
        {
            [Rva(0x11a36e0)] get { return SourceType.ALL; }
        }
        [Rva(0x11a3430)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a3430); }
        [Rva(0x11a3670)] public LegionModeOnlyCharacterOnRebornlike() { throw new NoImpl(0x11a3670); }
    }
}
