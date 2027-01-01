using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateAttackSelectorByBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public int _modeIndex;
        public string _blackboardKey;
        public bool _useNumberValue;
        public int _defaultNum;
        public string _defaultStr;

        public override SourceType allowedSource
        {
            [Rva(0x10ef250)] get { return SourceType.ALL; }
        }
        [Rva(0x10eef70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_targetType) as Unit;if(u==null||!u.hasAttack||blackboard==null||blackboard.Count==0)return false;if(_useNumberValue)u.UpdateAttackSelector(_blackboardKey,(FP)blackboard.GetIntOrDefault(_blackboardKey,_defaultNum,false),_modeIndex);else u.UpdateAttackSelector(_blackboardKey,blackboard.GetStringOrDefault(_blackboardKey,_defaultStr,false),_modeIndex);return true; }
        [Rva(0x10ef1b0)] public UpdateAttackSelectorByBlackboard() { throw new NoImpl(0x10ef1b0); }
    }
}
