using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RefreshextraTileGraphic : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1203880)] get { return SourceType.ALL; }
        }
        [Rva(0x12036c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12036c0); }
        [Rva(0x1203810)] public RefreshextraTileGraphic() { throw new NoImpl(0x1203810); }
    }
}
