using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignCardUIDToBlackBoard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackBoardKey;
        public bool _assignAsString;
        public bool _assignHostOrToken;
        public bool _assignAsKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e0350)] get { return SourceType.ALL; }
        }
        [Rva(0x10e00e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var ch=GetActionTarget(ref snapshot,_targetType) as Character;if(ch==null||string.IsNullOrEmpty(_blackBoardKey)||blackboard==null)return false;var uid=_assignHostOrToken?ch.tokenOrHostUid:ch.cardUid;if(!_assignAsString)blackboard.Assign(_blackBoardKey,uid);else{var k=HGString.UInt2Str(uid);if(_assignAsKey)blackboard.Assign(k,1f);else blackboard.Assign(_blackBoardKey,k);}return true; }
        [Rva(0x10e02f0)] public AssignCardUIDToBlackBoard() { throw new NoImpl(0x10e02f0); }
    }
}
