using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerPalsy : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1232eb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1232cc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_target) as Unit;if(u==null)return false;u.OnTriggerPalsy();return true; }
        [Rva(0x1232e40)] public TriggerPalsy() { throw new NoImpl(0x1232e40); }
    }
}
