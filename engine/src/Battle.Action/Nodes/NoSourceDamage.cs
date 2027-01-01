using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class NoSourceDamage : ActionNode, IDamageOrHealSourceNode
    {
        public DamageType _damageType;
        public string _damageKey;
        public bool _ignoreForSp;
        public bool _damageWithoutModify;
        public Modifier.SourceAttackType _attackType;
        public bool _isEnvDamage;
        public bool _isUndeadable;
        public Modifier.CancelReasonMask _ignoreCancelReasonMask;
        public bool _instantKillLikeDamage;
        public bool _isNotChangeableValue;
        public bool _multiplierByKey;
        public string _multiplierKey;
        public string _modifierKey;
        public bool _setOriginalSource;
        public ActionTargetType _originalSourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11645a0)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x1164600)] get { throw new NoImpl(0x1164600); }
        }
        [Rva(0x1163f90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(snapshot.target==null)return false;var atk=blackboard.GetFpOrDefault(_damageKey,(FP)0,true);if(_multiplierByKey)atk=atk*(FP)blackboard.GetIntOrDefault(_multiplierKey,1,false);var m=BattleUtil.CalculateDamageByAtkNoSource(atk,snapshot.target,_damageType,SourceApplyWay.NONE,blackboard.GetFpOrDefault("atk_scale",(FP)1,false),_attackType);if(!string.IsNullOrEmpty(_modifierKey))m.AddCustomKey(_modifierKey);m.ignoreForSp=_ignoreForSp;if(_damageWithoutModify)m.SetSharedFlag(Modifier.SharedFlagIndex.DAMAGE_WITHOUT_MODIFY);if(blackboard.GetBoolOrDefault("environment_dmage_flag",_isEnvDamage,false))m.SetSharedFlag(Modifier.SharedFlagIndex.IS_ENVIRONMENT_DAMAGE);if(_isUndeadable)m.SetSharedFlag(Modifier.SharedFlagIndex.DAMAGE_IS_UNDEADABLE_THIS_TIME);if(_ignoreCancelReasonMask!=Modifier.CancelReasonMask.NONE)m.SetIgnoreCancelReasonMask(_ignoreCancelReasonMask);if(_instantKillLikeDamage)m.SetSharedFlag(Modifier.SharedFlagIndex.INSTANT_KILL_LIKE_DAMAGE);if(_isNotChangeableValue)m.SetSharedFlag(Modifier.SharedFlagIndex.IS_NOT_CHANGEABLE_VALUE_MODIFIER);if(_setOriginalSource){var o=GetActionTarget(ref snapshot,_originalSourceType);if(o!=null)m.AssignOriginalSource(o);}return snapshot.target.ApplyModifier(ref m,false); }
        [Rva(0x1164450)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x11644b0)] public NoSourceDamage() { throw new NoImpl(0x11644b0); }
    }
}
