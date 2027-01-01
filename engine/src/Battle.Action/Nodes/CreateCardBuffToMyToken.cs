using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffToMyToken : BaseCreateCardBuff
    {
        public override SourceType allowedSource
        {
            [Rva(0x110e840)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110e5a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;var c=GetActionTarget(ref snapshot,ActionTargetType.BUFF_OWNER) as Character;if(b==null||c==null||c.tokenOrHostUid==0||c.isToken)return false;var card=BattleController.instance.GetDeck(c.playerSide).FindCard(c.tokenOrHostUid);if(card==null)return false;DoCreateCardBuff(b,blackboard,card);return true; }
        [Rva(0x110e7a0)] public CreateCardBuffToMyToken() { throw new NoImpl(0x110e7a0); }
    }
}
