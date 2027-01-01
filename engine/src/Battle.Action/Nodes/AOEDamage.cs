using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AOEDamage : ActionNode, IDamageOrHealSourceNode, IBuffSource, IEffectSource
    {
        public bool _useAbilitySourceSide;
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public DamageType _damageType;
        public SourceApplyWay _sourceApplyWay;
        public TargetOptions _targetOptions;
        public bool _excludeTarget;
        public string _rangeId;
        public bool _useRadius;
        public bool _useDynamicTreeForRadius;
        public float _radius;
        public bool _useAbilitySelector;
        public string _abilityName;
        public string _damageScale;
        public BuffData[] _buffs;
        public Modifier.SourceAttackType _attackType;
        public bool _createEffect;
        public string _hitEffectKey;
        public bool _hitEffectUseSourceFaceTo;
        public bool _useDamageFromBB;
        public string _damageKey;
        public bool _isNoSourceDamage;
        public bool _checkTargetAlive;
        public string _modifierKey;
        public string _maxTargetCountKey;
        public FilterUtil.FilterType _filterType;
        public TargetOptions m_targetOptions;

        public override SourceType allowedSource
        {
            [Rva(0x1169bc0)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x1169c20)] get { throw new NoImpl(0x1169c20); }
        }
        [Rva(0x1168380)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(_useAbilitySourceSide && snapshot.source==null)return false;var src=GetActionTarget(ref snapshot,_sourceType);if(!_useAbilitySourceSide && src==null)return false;
            m_targetOptions=_targetOptions;var from=_useAbilitySourceSide?snapshot.source:src;m_targetOptions.Init(from.side,from.playerSide,from);var target=GetActionTarget(ref snapshot,_targetType);
            using(var list=_TryGetEntities_DISPOSE(src,target,blackboard,out bool failed)){if(failed){m_targetOptions=default;return false;}
                var key=_createEffect?blackboard.GetStringOrDefault("effect",_hitEffectKey,false):string.Empty;_DoAoeBuffAndDamage(blackboard,snapshot,list,target,src,blackboard.GetFpOrDefault(_damageScale,(FP)1f,false),key);m_targetOptions=default;return true;} }
        [Rva(0x11694b0)] public ReusableList<Entity> _TryGetEntities_DISPOSE(Entity source, Entity target, Blackboard blackboard, out bool failed) { failed=false;if(target==null)return null;Func<Entity,bool> same=e=>source==null || source.mapLayer==e.mapLayer;
            if(_useRadius){float r=blackboard.GetFloatOrDefault("range_radius",_radius,true);if(_useDynamicTreeForRadius)throw new NoImpl(0xa1c360);return LitePhysicsUtil.FindTargetsInCircle_DISPOSE(r,target.mapPosition,m_targetOptions,same);}
            if(_useAbilitySelector){Ability a=null;if(!string.IsNullOrEmpty(_abilityName))a=source.TryFindFirstAttachedAbility(_abilityName);if(a==null || a.selector==null){failed=true;return null;}return a.selector.FindTargets_DISPOSE(target.mapPosition);}
            return LitePhysicsUtil.FindTargetsInBox_DISPOSE(blackboard.GetStringOrDefault("range_id",_rangeId,true),target.gridPosition,target.direction,m_targetOptions,same); }
        [Rva(0x1168cd0)] public void _DoAoeBuffAndDamage(Blackboard blackboard, Context.Snapshot snapshot, ReusableList<Entity> targets, Entity target, Entity source, FP damageScale, string effectKey) { if(targets==null)return;if(!string.IsNullOrEmpty(_maxTargetCountKey))FilterUtil.Filter(targets,source,blackboard.GetIntOrDefault(_maxTargetCountKey,0x7fffffff,true),_filterType);
            for(int i=0;i<targets.Count;i++){if(targets[i]==target && _excludeTarget || _checkTargetAlive && !targets[i].alive)continue;
                if(_buffs!=null)for(int k=0,n=_buffs.Length;k<n;k++){var bb=new Blackboard(blackboard);targets[i].AddBuff(_buffs[k],source,snapshot.buff.ability,bb,null,null,null);}
                _DealDamageAndEffect(source,targets[i],damageScale,effectKey,blackboard);} }
        [Rva(0x11689a0)] public void _DealDamageAndEffect(Entity source, Entity target, FP damageScale, string effectKey, Blackboard blackboard) { var m=_GetModifier(source,target,damageScale,blackboard);if(!string.IsNullOrEmpty(_modifierKey))m.AddCustomKey(_modifierKey);BattleUtil.AddCustomKeyFromBlackboard(ref m,blackboard,null);target.ApplyModifier(ref m,false);if(!_createEffect)return;
            if(_hitEffectUseSourceFaceTo && source!=null){var f=source.faceTo;BattleController.instance.CreateEffect(effectKey,target,source,new Vector3(f.x,f.y,0f),1f);}else BattleController.instance.CreateEffect(effectKey,target,source,1f); }
        [Rva(0x1169190)] public Modifier _GetModifier(Entity source, Entity target, FP damageScale, Blackboard blackboard) { if(!_isNoSourceDamage)return _useDamageFromBB?BattleUtil.CalculateDamageByAtkWithSourceNoOnCalDmg(blackboard.GetFpOrDefault(_damageKey,(FP)0,true),source,target,_damageType,_sourceApplyWay,damageScale,_attackType):BattleUtil.CalculateDamageBySource(source,target,_damageType,_sourceApplyWay,damageScale,_attackType);
            return BattleUtil.CalculateDamageByAtkNoSource(_useDamageFromBB?blackboard.GetFpOrDefault(_damageKey,(FP)0,true):source.atk,target,_damageType,_sourceApplyWay,damageScale,_attackType); }
        [Rva(0x1168940)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x11687f0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11687f0); }
        [Rva(0x1168890)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x1168890); }
        [Rva(0x1169ac0)] public AOEDamage() { throw new NoImpl(0x1169ac0); }
    }
}
