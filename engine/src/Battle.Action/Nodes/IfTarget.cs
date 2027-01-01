using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfTarget : ActionNode
    {
        public ActionTargetType _targetType;
        public MotionMask _motionMask;
        public bool _checkTargetAlive;
        public bool _checkApplyWay;
        public bool _checkTargetUnitType;
        public UnitType _unitType;
        public SourceApplyWay _applyWay;
        public bool _checkTargetFree;
        public bool _checkMotionTargetFree;

        public override SourceType allowedSource
        {
            [Rva(0x121ad40)] get { return SourceType.ALL; }
        }
        [Rva(0x121aae0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType);if(x==null||(((int)_motionMask>>((int)x.changeableMotionMode&31))&1)==0||_checkTargetFree&&x.isTargetFree||_checkMotionTargetFree&&x.isMotionTargetFree||_checkTargetAlive&&!x.alive||_checkApplyWay&&(_applyWay&x.allApplyWay)!=_applyWay)return false;if(!_checkTargetUnitType)return true;return _unitType==UnitType.CHARACTER?(x as Character)!=null:_unitType==UnitType.ENEMY && (x as Enemy)!=null; }
        [Rva(0x121acd0)] public IfTarget() { throw new NoImpl(0x121acd0); }

        public enum UnitType
        {
            NONE = 0,
            CHARACTER = 1,
            ENEMY = 2,
        }
    }
}
