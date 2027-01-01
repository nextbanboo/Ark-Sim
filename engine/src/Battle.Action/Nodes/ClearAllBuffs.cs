using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ClearAllBuffs : ActionNode
    {
        public ActionTargetType _targetType;
        public List<string> _retainedBuffsWhenClear;
        public bool _alsoRemoveDurableBuff;

        public override SourceType allowedSource
        {
            [Rva(0x10f46a0)] get { return SourceType.ALL; }
        }
        [Rva(0x10f4470)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_targetType);if(e==null||!e.alive)return false;if(CollectionExtensions.SafeCount(_retainedBuffsWhenClear)==0)e.buffContainer.Clear(false);else e.buffContainer.ClearWithWhiteList(_retainedBuffsWhenClear,_alsoRemoveDurableBuff);return true; }
        [Rva(0x10f45e0)] public ClearAllBuffs() { throw new NoImpl(0x10f45e0); }
    }
}
