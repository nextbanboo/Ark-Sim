using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyOverlapTakeEffect : ActionNode
    {
        public ActionTargetType _target;
        public bool _isOverlapTakeEffect;

        public override SourceType allowedSource
        {
            [Rva(0x1277550)] get { return SourceType.ALL; }
        }
        [Rva(0x1277390)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_target) as Character;if(c==null)return false;c.ModifyOverlapTakeEffect(_isOverlapTakeEffect);return true; }
        [Rva(0x12774f0)] public ModifyOverlapTakeEffect() { throw new NoImpl(0x12774f0); }
    }
}
