using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Headb2AttackHighlandAOEBase : AbilityStandard.Behaviour, IBuffSource, IEffectSource
{
    public string _rangeRadiusKey;
    public float _splashRadius;
    public DamageType _damageType;
    public SourceApplyWay _sourceApplyWay;
    public TargetOptions _targetOptions;
    public bool _excludeTarget;
    public string _rangeId;
    public bool _useAbilitySelector;
    public string _abilityName;
    public string _atkScaleKey;
    public BuffData[] _buffs;
    public Modifier.SourceAttackType _attackType;
    public string _tileEffectKey;
    public string _hitEffectKey;
    public string _maxTargetCountKey;
    public FilterUtil.FilterType _filterType;
    public string _aoeAudioSignal;
    public TargetOptions m_targetOptions;

    [Rva(0x6299d0)] public override void Init(AbilityStandard ability) { this.ability = ability; }
    [Rva(0x629ad0)] public override void SetData(Blackboard blackboard) { }
    [Rva(0x629a50)] public override void OnCastFinish(Ability.FinishReason reason) { }
    [Rva(0x62a240)] public virtual List<Tile> _GetNeighborTiles(Tile tile) { var r=new List<Tile>(4);foreach(var d in new[]{new GridPosition(1,0),new GridPosition(-1,0),new GridPosition(0,-1),new GridPosition(0,1)}){var n=Map.instance.GetTile(new GridPosition(tile.gridPosition.row+d.row,tile.gridPosition.col+d.col));if(n!=null)r.Add(n);}return r; }
    [Rva(0x62a560)] public virtual void _TriggerAOEFromTile(Tile tile, Entity entity, Blackboard blackboard) { var c=entity as Character;if(c==null||!c.alive)return;m_targetOptions=_targetOptions;m_targetOptions.Init(c.side,c.playerSide,c);using(var ts=_TryGetEntities_DISPOSE(c,tile,blackboard,out var failed)){if(!failed){var scale=blackboard.GetFpOrDefault(_atkScaleKey,(FP)1,false);_DoAoeBuffAndDamage(blackboard,ts,tile,c,scale);BattleController.PlayAudioAtPos("ON_CUSTOM_TRIGGER",_aoeAudioSignal,tile.worldPosition,null);}m_targetOptions=default;} }
    [Rva(0x62a990)] public virtual ReusableList<Entity> _TryGetEntities_DISPOSE(Entity source, Tile tile, Blackboard blackboard, out bool failed) { var display=new __c__DisplayClass23_0{source=source};failed=false;if(!_useAbilitySelector){var id=blackboard.GetStringOrDefault("range_id",_rangeId,true);return LitePhysicsUtil.FindTargetsInBox_DISPOSE(id,tile.gridPosition,SharedConsts.Direction.LEFT,m_targetOptions,display.__TryGetEntities_DISPOSE_b__0);}if(!string.IsNullOrEmpty(_abilityName)){var a=source.TryFindFirstAttachedAbility(_abilityName);if(a!=null&&a.selector!=null)return a.selector.FindTargets_DISPOSE(tile.mapPosition);}failed=true;return null; }
    [Rva(0x629df0)] public virtual void _DoAoeBuffAndDamage(Blackboard blackboard, ReusableList<Entity> targets, Tile tile, Entity source, FP damageScale) { if(targets==null)return;if(!string.IsNullOrEmpty(_maxTargetCountKey))FilterUtil.Filter(targets,source,blackboard.GetIntOrDefault(_maxTargetCountKey,int.MaxValue,true),_filterType);for(int i=0;i<targets.Count;i++){if(_buffs!=null)for(int j=0;j<_buffs.Length;j++){var b=new Blackboard(blackboard);targets[i].AddBuff(_buffs[j],source,ability,b,null,null,null);}_DealDamageAndEffect(source,targets[i],damageScale,blackboard);} }
    [Rva(0x629b80)] public virtual void _DealDamageAndEffect(Entity source, Entity target, FP damageScale, Blackboard blackboard) { var m=_GetModifier(source,target,damageScale,blackboard);target.ApplyModifier(ref m,false);if(!string.IsNullOrEmpty(_hitEffectKey))BattleController.instance.CreateEffect(_hitEffectKey,target,source,1f); }
    [Rva(0x62a100)] public virtual Modifier _GetModifier(Entity source, Entity target, FP damageScale, Blackboard blackboard) { return BattleUtil.CalculateDamageBySource(source,target,_damageType,_sourceApplyWay,damageScale,_attackType); }
    [Rva(0x629850)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x629850); }
    [Rva(0x6298f0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x6298f0); }
    [Rva(0x62ad50)] public Headb2AttackHighlandAOEBase() { throw new NoImpl(0x62ad50); }

    public sealed partial class __c__DisplayClass23_0
    {
        public Entity source;

        [Rva(0x52acc0)] public __c__DisplayClass23_0() { }
        [Rva(0x633020)] public bool __TryGetEntities_DISPOSE_b__0(Entity entity) { return source==null||source.mapLayer==entity.mapLayer; }
    }
}
