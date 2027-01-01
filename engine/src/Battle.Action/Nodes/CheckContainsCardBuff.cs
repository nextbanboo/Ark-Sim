using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckContainsCardBuff : ActionNode
    {
        public ActionTargetType _target;
        public bool _selectTargetHostOrToken;
        public string _key;
        public bool _readBuffKeyFromBlackboard;
        public bool _checkSourceUid;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11077e0)] get { return SourceType.ALL; }
        }
        [Rva(0x11074d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_target) as Character;if(c==null)return false;uint uid=c.cardUid;if(_selectTargetHostOrToken && c.data.tokenOrHostUniqueId!=0)uid=c.data.tokenOrHostUniqueId;var card=BattleController.instance.GetDeck(c).FindCard(uid);if(card==null)return false;var key=_readBuffKeyFromBlackboard?blackboard.GetStringOrDefault(_key,_key,true):_key;
            if(!_checkSourceUid)return card.ContainsCardBuff(key);var s=GetActionTarget(ref snapshot,_sourceType) as Character;return s!=null && card.ContainsCardBuffFromSpecificSource(key,s.cardUid); }
        [Rva(0x1107780)] public CheckContainsCardBuff() { throw new NoImpl(0x1107780); }
    }
}
