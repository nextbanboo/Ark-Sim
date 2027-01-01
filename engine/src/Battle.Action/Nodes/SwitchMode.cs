using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchMode : ActionNode
    {
        public int _modeIndex;
        public bool _loadModeFromBlackboard;
        public bool _restoreDefault;
        public bool _restartFSM;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x111ab60)] get { return SourceType.ALL; }
        }
        [Rva(0x111a940)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_targetType) as Unit;if(u==null)return false;if(!_loadModeFromBlackboard || !blackboard.TryGetInt("mode",out var mode))mode=_modeIndex;if(_restoreDefault)u.SwitchToDefaultMode(_restartFSM);else u.SwitchMode(mode,_restartFSM);return true; }
        [Rva(0x111ab00)] public SwitchMode() { throw new NoImpl(0x111ab00); }
    }
}
