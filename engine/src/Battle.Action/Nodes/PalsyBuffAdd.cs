using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class PalsyBuffAdd : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1118ae0)] get { return SourceType.ALL; }
        }
        [Rva(0x1118900)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_targetType) as Unit;if(u==null)return false;u.palsyController.OnPalsyStackAdd(snapshot.buff);return true; }
        [Rva(0x1118a70)] public PalsyBuffAdd() { throw new NoImpl(0x1118a70); }
    }
}
