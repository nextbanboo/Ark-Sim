using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HideEntityGraphicOrNot : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _hide;
        public bool _hideFixed;
        public bool _hideEnemyUI;

        public override SourceType allowedSource
        {
            [Rva(0x1272bf0)] get { return SourceType.ALL; }
        }
        [Rva(0x1272660)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1272660); }
        [Rva(0x12729b0)] public void _HideCharacter(Character unit, bool hide) { throw new NoImpl(0x12729b0); }
        [Rva(0x1272b80)] public HideEntityGraphicOrNot() { throw new NoImpl(0x1272b80); }
    }
}
