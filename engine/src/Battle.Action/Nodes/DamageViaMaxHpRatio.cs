using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DamageViaMaxHpRatio : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _targetType;
        public bool _getMaxHpFromTarget;
        public DamageType _damageType;
        public SourceApplyWay _applyWay;
        public bool _ignoreForSp;
        public bool _isUndeadable;
        public Modifier.SourceAttackType _attackType;
        public bool _skipModifierEvent;
        public bool _multiplyByKey;
        public string _multiplierKey;
        public bool _noSourceDamage;

        public override SourceType allowedSource
        {
            [Rva(0x115e140)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x115e1a0)] get { throw new NoImpl(0x115e1a0); }
        }
        [Rva(0x115dbe0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var target=GetActionTarget(ref snapshot,_targetType);if(target==null)return false;var from=target;if(_getMaxHpFromTarget){if(snapshot.source==null)return false;from=snapshot.source;}var hp=from.maxHp;var r=blackboard.GetFpOrDefault("hp_ratio",(FP)0,true);if(_multiplyByKey)r=r*(FP)blackboard.GetIntOrDefault(_multiplierKey,1,false);
            var m=snapshot.source!=null && !_noSourceDamage?BattleUtil.CalculateDamageByAtkWithSourceNoOnCalDmg(r*hp,snapshot.source,target,_damageType,_applyWay,FP.One,_attackType):BattleUtil.CalculateDamageByAtkNoSource(r*hp,target,_damageType,_applyWay,FP.One,_attackType);
            m.ignoreForSp=_ignoreForSp;if(_skipModifierEvent)m.SetSharedFlag((Modifier.SharedFlagIndex)7);if(_isUndeadable)m.SetSharedFlag((Modifier.SharedFlagIndex)8);return target.ApplyModifier(ref m,false); }
        [Rva(0x115e040)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x115e0a0)] public DamageViaMaxHpRatio() { throw new NoImpl(0x115e0a0); }
    }
}
