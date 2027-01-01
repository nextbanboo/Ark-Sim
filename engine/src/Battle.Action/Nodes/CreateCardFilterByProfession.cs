using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardFilterByProfession : BaseCreateCardBuff
    {
        public ProfessionCategory _profession;

        public override SourceType allowedSource
        {
            [Rva(0x110fcb0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110f9b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;if(b==null)return false;var c=GetActionTarget(ref snapshot,ActionTargetType.BUFF_OWNER) as Character;var cards=BattleController.instance.GetDeck(c).cards;int n=cards?.Length??0;for(int i=0;i<n;i++){var p=cards[i];if((_profession&p.data.profession)==p.data.profession)DoCreateCardBuff(b,blackboard,p);}return true; }
        [Rva(0x110fc10)] public CreateCardFilterByProfession() { throw new NoImpl(0x110fc10); }
    }
}
