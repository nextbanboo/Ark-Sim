using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfDamageTargetSide : ActionNode
    {
        public SideType _sideMask;
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x12191c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1219000)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var s=GetActionTarget(ref snapshot,_sourceType);var t=GetActionTarget(ref snapshot,_targetType);return s!=null&&t!=null&&(t.side&BattleUtil.ConvertSideType(s.side,_sideMask))==t.side; }
        [Rva(0x1219140)] public IfDamageTargetSide() { throw new NoImpl(0x1219140); }
    }
}
