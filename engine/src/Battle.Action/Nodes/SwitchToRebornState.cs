using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchToRebornState : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isForce;

        public override SourceType allowedSource
        {
            [Rva(0x127fee0)] get { return SourceType.ALL; }
        }
        [Rva(0x127fb50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_targetType) as Unit;if(u==null)return false;var list=u.talents;for(int i=0;i<CollectionExtensions.SafeCount(list);i++)if(list[i] is ManualTriggerRebornTalent t&&t!=null&&t.isAttached&&t.CanBeManualTriggered(out var data)){u.OnReborn(data);return true;}return false; }
        [Rva(0x127fe70)] public SwitchToRebornState() { throw new NoImpl(0x127fe70); }
    }
}
