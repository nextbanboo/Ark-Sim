using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CharSearchBlockeeImmediate : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1259990)] get { return SourceType.ALL; }
        }
        [Rva(0x12597d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_targetType) as Character; if(c==null)return false;c.SearchBlockeeImmediate();return true; }
        [Rva(0x1259930)] public CharSearchBlockeeImmediate() { throw new NoImpl(0x1259930); }
    }
}
