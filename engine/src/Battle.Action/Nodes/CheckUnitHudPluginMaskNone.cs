using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckUnitHudPluginMaskNone : ActionNode
    {
        public ActionTargetType _targetType;
        public Torappu.Battle.UI.HudPluginMask _hudPluginMask;

        public override SourceType allowedSource
        {
            [Rva(0x11fa080)] get { return SourceType.ALL; }
        }
        [Rva(0x11f9ea0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f9ea0); }
        [Rva(0x11fa020)] public CheckUnitHudPluginMaskNone() { throw new NoImpl(0x11fa020); }
    }
}
