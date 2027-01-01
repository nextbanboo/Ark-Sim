using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignDirectionToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isReverse;
        public string _blackboardKey;
        public bool _fromTokenOrHost;
        public bool _useFaceLOrR;

        public override SourceType allowedSource
        {
            [Rva(0x10e2920)] get { return SourceType.ALL; }
        }
        [Rva(0x10e2510)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType);if(x==null||string.IsNullOrEmpty(_blackboardKey))return false;SharedConsts.Direction d;if(!_fromTokenOrHost){d=_useFaceLOrR?x.faceLOrR:x.direction;if(_isReverse)d=SharedConsts.Opposite(d);}else{var c=x as Character;if(c==null)return false;using var l=BattleController.AllocateEntityList_DISPOSE();c.FetchTokenOrHost(128,l,null);if(l.Count==0)return false;d=_isReverse?SharedConsts.Opposite(x.direction):l[0].direction;}blackboard.Assign(_blackboardKey,(float)d);return true; }
        [Rva(0x10e2890)] public AssignDirectionToBB() { throw new NoImpl(0x10e2890); }
    }
}
