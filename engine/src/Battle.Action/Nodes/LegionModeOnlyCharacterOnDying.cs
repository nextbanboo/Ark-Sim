using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyCharacterOnDying : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11a33d0)] get { return SourceType.ALL; }
        }
        [Rva(0x11a3200)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a3200); }
        [Rva(0x11a3360)] public LegionModeOnlyCharacterOnDying() { throw new NoImpl(0x11a3360); }
    }
}
