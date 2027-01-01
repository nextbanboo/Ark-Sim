using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignTokenCntToBB : ActionNode
    {
        public ActionTargetType _actionTargetType;
        public bool _useTargetHost;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x1281400)] get { return SourceType.ALL; }
        }
        [Rva(0x1281090)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(string.IsNullOrEmpty(_blackboardKey))return false;using(var list=BattleController.AllocateEntityList_DISPOSE()){var c=GetActionTarget(ref snapshot,_actionTargetType) as Character;if(c==null)return false;if(_useTargetHost){c=c.FetchHost() as Character;if(c==null)return false;}c.FetchTokenOrHost(0x80,list,null);blackboard.Assign(_blackboardKey,(float)list.Count);return true;} }
        [Rva(0x12813a0)] public AssignTokenCntToBB() { throw new NoImpl(0x12813a0); }
    }
}
