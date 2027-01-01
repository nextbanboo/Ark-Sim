using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyTemporaryAddEachProfessionStatus : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11ab540)] get { return SourceType.ALL; }
        }
        [Rva(0x11ab2d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ab2d0); }
        [Rva(0x11ab4d0)] public LegionModeOnlyTemporaryAddEachProfessionStatus() { throw new NoImpl(0x11ab4d0); }
    }
}
