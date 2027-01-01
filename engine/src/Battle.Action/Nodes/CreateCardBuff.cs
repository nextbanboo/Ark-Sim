using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuff : BaseCreateCardBuff
    {
        public ActionTargetType _target;
        public bool _donotInheritBlackboard;

        public override SourceType allowedSource
        {
            [Rva(0x110f950)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110f490)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;if(b==null)return false;var c=GetActionTarget(ref snapshot,_target) as Character;if(c==null)return false;var deck=BattleController.instance.GetDeck(c);if(deck==null){DLog.LogError(LogChannel.BATTLE_LOG,string.Concat("|CreateCardBuff| Deck not found ",c.id,", ",c.playerSide.ToString(),",",string.Format("{0}",BattleController.instance.sortedActivePlayers?.Count??0)));return false;}var card=deck.FindCard(c.cardUid);if(card==null)return false;if(_donotInheritBlackboard)blackboard=new Blackboard();DoCreateCardBuff(b,blackboard,card);return true; }
        [Rva(0x110f8b0)] public CreateCardBuff() { throw new NoImpl(0x110f8b0); }
    }
}
