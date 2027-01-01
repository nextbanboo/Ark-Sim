using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InterruptAbility : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;
        public bool _loadFromBlackboard;
        public bool _stopAffect;
        public bool _emitAttackFinishOnly;
        public bool _useCurrentAbility;
        public bool _useBlackboardCardUidAsOwner;

        public bool useBlackboardAbility
        {
            [Rva(0x122cc50)] get { return _useCurrentAbility == false; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x122cbf0)] get { return SourceType.ALL; }
        }
        [Rva(0x122c830)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_ownerType) as Unit;if(u==null)return false;Ability a;if(_useCurrentAbility)a=snapshot.buff.ability;else{var name=_loadFromBlackboard?blackboard.GetStringOrDefault("ability_name",_abilityName,false):_abilityName;Entity owner=u;if(_useBlackboardCardUidAsOwner){uint id=(uint)blackboard.GetIntOrDefault("card_uid",0,false);if(id==0)return false;owner=BattleController.instance.unitManager.GetFirstCharacterByUid(id);if(owner==null)return false;}if(!owner.TryFindFirstAttachedAbility(name,out a,false))return false;}if(a==null)return true;if(_emitAttackFinishOnly){u.eventPool.Emit((Entity.Event)20,a);return true;}if(!_stopAffect)return a.InterruptIfNot();a.StopAffect();return true; }
        [Rva(0x122cb60)] public InterruptAbility() { throw new NoImpl(0x122cb60); }
    }
}
