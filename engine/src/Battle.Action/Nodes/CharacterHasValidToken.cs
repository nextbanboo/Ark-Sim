using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CharacterHasValidToken : ActionNode
    {
        public ActionTargetType _hostType;

        public override SourceType allowedSource
        {
            [Rva(0x11f3510)] get { return SourceType.ALL; }
        }
        [Rva(0x11f31c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_hostType) as Character;if(c==null)return false;using var list=BattleController.AllocateEntityList_DISPOSE();c.FetchTokenOrHost(128,list,null);for(int i=0;i<list.Count;i++){var u=list[i];if(u!=null && u.isValid && u.alive)return true;}return false; }
        [Rva(0x11f34a0)] public CharacterHasValidToken() { throw new NoImpl(0x11f34a0); }
    }
}
