using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InstantKill : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _killSource;
        public bool _noSource;
        public bool _withdrawIfRallyPoint;
        public bool _resultIfInRallyPointMode;
        public bool _skipReborn;
        public bool _noReason;
        public bool _markReachExit;
        public bool _switchState;

        public override SourceType allowedSource
        {
            [Rva(0x11789c0)] get { return SourceType.ALL; }
        }
        [Rva(0x11786e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var t=_killSource?snapshot.source:GetActionTarget(ref snapshot,_targetType);if(t==null)return false;var rally=t as RallyPoint;if(_withdrawIfRallyPoint && rally!=null)return rally.inRallyPointMode?_resultIfInRallyPointMode:rally.Withdraw(false,false,true,false);
            if(_noReason)t.FinishWithNoReason();else if(_markReachExit)t.FinishWithReachExit(_switchState);else t.Suicide(_noSource,_skipReborn);return t.alive; }
        [Rva(0x1178960)] public InstantKill() { throw new NoImpl(0x1178960); }
    }
}
