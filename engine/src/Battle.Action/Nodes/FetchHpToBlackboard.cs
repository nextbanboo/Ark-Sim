using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FetchHpToBlackboard : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _targetType;
        public DamageType _damageType;
        public string _blackboardStr;
        public string _buffNameOfBlackboard;
        public bool _isHpRatio;
        public bool _skipModifierEvent;

        public override SourceType allowedSource
        {
            [Rva(0x11778c0)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x1177920)] get { throw new NoImpl(0x1177920); }
        }
        [Rva(0x11777c0)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x1177430)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var t=GetActionTarget(ref snapshot,_targetType);if(t==null)return false;if(!string.IsNullOrEmpty(_buffNameOfBlackboard)){var b=t.buffContainer.GetFirstBuffByKey(_buffNameOfBlackboard);if(b==null)return false;blackboard=b.blackboard;}
            if(!blackboard.TryGetFP(_blackboardStr,out var v))return false;v=_isHpRatio?(v-t.hpRatio)*t.maxHp:v-t.hp;if(!(v!=(FP)0))return false;var m=Modifier.NewHp(v,snapshot.source,snapshot.target);m.ignoreForSp=false;if(_skipModifierEvent)m.SetSharedFlag((Modifier.SharedFlagIndex)7);return t.ApplyModifier(ref m,false); }
        [Rva(0x1177820)] public FetchHpToBlackboard() { throw new NoImpl(0x1177820); }
    }
}
