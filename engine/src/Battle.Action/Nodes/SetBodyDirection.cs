using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetBodyDirection : ActionNode
    {
        public ActionTargetType _targetType;
        public SharedConsts.Direction _direction;
        public bool _includeFace;
        public bool _onlyChangeFace;
        public bool _useSourceDirection;
        public ActionTargetType _directionSourceType;
        public bool _useDirectionFromBlackboard;
        public string _directionKey;
        public bool _force;

        public override SourceType allowedSource
        {
            [Rva(0x127a7e0)] get { return SourceType.ALL; }
        }
        [Rva(0x127a470)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_targetType);if(e==null)return false;int d=(int)_direction;if(_useDirectionFromBlackboard)d=blackboard.GetIntOrDefault(_directionKey,3,true);if(_useSourceDirection){var s=GetActionTarget(ref snapshot,_directionSourceType);if(s!=null)d=(int)s.direction;}var v=SharedConsts.FOUR_WAYS[d];if(_onlyChangeFace)e.FaceTo(v,_force,false);else if(_includeFace)e.SetBodyAndFaceDirection(v,_force);else e.SetBodyDirection(v,_force);return true; }
        [Rva(0x127a740)] public SetBodyDirection() { throw new NoImpl(0x127a740); }
    }
}
