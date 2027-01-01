using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishHostCardBuffByKey : ActionNode
    {
        public string _cardBuffKey;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1113fb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1113d80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_sourceType) as Character;if(c==null)return false;var card=BattleController.instance.GetDeck(c).FindCard(c.data.tokenOrHostUniqueId);if(card==null)return false;card.FinishCardBuffByKey(_cardBuffKey);return true; }
        [Rva(0x1113f40)] public FinishHostCardBuffByKey() { throw new NoImpl(0x1113f40); }
    }
}
