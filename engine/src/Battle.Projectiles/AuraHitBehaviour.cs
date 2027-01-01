using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class AuraHitBehaviour : Projectile.Behaviour, IBuffSource
{
    public const int TRIGGER_TICK = 10;
    public TargetOptions _targetOptions;
    public Range _rangeToLoad;
    public TargetValidator _targetValidator;
    public BuffData[] _buffs;
    public bool _onlyCheckHitWhenReachTarget;
    public bool _hitTargetNoDamage;
    public bool _manuallyTickInterval;
    public int _tickInterval;
    public bool _checkVerifyTargetOnTick;
    public bool _trackSourceByCardUid;
    public int m_layerMask;
    public bool m_collisionHandlerInited;
    public List<Collider2D> m_colliders;
    public Dictionary<ObjectPtr<Entity>, TargetMeta> m_targetMap;
    public ObjectPtr<Character> m_charSource;
    public uint m_sourceCardUid;
    public Torappu.Battle.Abilities.AuraAbility.ITargetEnterExitHandler m_eeHandler;

    public HashSet<Entity> validTargets { get; set; }
    public Range rangeToLoad
    {
        [Rva(0xdec220)] get { return _rangeToLoad; }
    }
    public bool onlyCheckHitWhenReachTarget
    {
        [Rva(0xdec1c0)] get { return _onlyCheckHitWhenReachTarget; }
    }
    public Torappu.Battle.Abilities.AuraAbility.ITargetEnterExitHandler eeHandler
    {
        [Rva(0xdebe90)] get {
        if (m_eeHandler == null)
        {
            int period = _manuallyTickInterval ? _tickInterval : 10;
            if (_checkVerifyTargetOnTick)
                m_eeHandler = new Abilities.AuraAbilityRealCheck.TargetEnterExitRealCheckHandler(
                    new Abilities.AuraAbilityRealCheck.TargetEnterExitRealCheckHandler.Options
                    {
                        periodTick = period, checkFunc = _DoTargetCheck,
                        enterFunc = _DoTargetEnter, exitFunc = _DoTargetExit
                    });
            else
                m_eeHandler = new Abilities.AuraAbility.TargetEnterExitHandler(
                    new Abilities.AuraAbility.TargetEnterExitHandler.Options
                    {
                        periodTick = period, checkAndEnterFunc = _DoTargetCheckAndEnter, exitFunc = _DoTargetExit
                    });
        }
        return m_eeHandler;
    }
    }
    [Rva(0xdea5f0)] public bool _DoTargetCheck(Entity target) { return projectile!=null && target!=null && target.alive && _targetOptions.VerifyTargetWithoutCheckingTargetSide(target,false) && (_targetValidator==null || _targetValidator.Validate(target)); }
    [Rva(0xdea560)] public bool _DoTargetCheckAndEnter(Entity target) { return _DoTargetCheck(target) && _DoTargetEnter(target); }
    [Rva(0xdea820)] public bool _DoTargetEnter(Entity target) { if(projectile==null || target==null)return false;validTargets.Add(target);var meta=new TargetMeta();if(projectile!=null && !projectile.isStopped)target.AddBuffsToIdList(meta.buffIds,_buffs,projectile.source,projectile.ability,projectile.blackboard,null,projectile);
        m_targetMap[target]=meta;if(_hitTargetNoDamage)projectile.ApplyAtkScaleToDamageNode((FP)0,false,false,false);projectile.DealHitTarget(target,false);return true; }
    [Rva(0xdeac60)] public void _DoTargetExit(Entity target) { if(target==null)return;validTargets.Remove(target);if(m_targetMap.TryGetValue(target,out var meta)){target.RemoveBuffs(meta.buffIds);meta.buffIds.Clear();m_targetMap.Remove(target);}if(projectile!=null)projectile.DealHitTargetLeft(target); }
    [Rva(0xde9bf0)] public void OnTriggerEnter2D(Collider2D collision) { if(!BattleController.hasInstance || projectile==null)return;if(Layers.BelongToLayerMask(collision.gameObject,Layers.DEATH_AREA_MASK)){Stop();return;}
        if(!Layers.BelongToLayerMask(collision.gameObject,m_layerMask))return;var target=collision.GetComponent<Entity>();if(target!=null)eeHandler.OnTargetEnter(target,behaviourUniqueId); }
    [Rva(0xde9e70)] public void OnTriggerExit2D(Collider2D collision) { if(!BattleController.hasInstance || !Layers.BelongToLayerMask(collision.gameObject,m_layerMask))return;var target=collision.GetComponent<Entity>();if(target!=null){validTargets.Remove(target);eeHandler.OnTargetExit(target,behaviourUniqueId);} }
    [Rva(0xde99f0)] public override void OnTick(FP deltaTime) { _RefreshSourceForCardUidTracking();if(_targetValidator!=null)_targetValidator.OnTick(deltaTime);
        if(_onlyCheckHitWhenReachTarget && projectile.hasReached && !m_collisionHandlerInited){_InitCollisionHandler();_EnableColliders(true);return;}
        if(projectile!=null && m_collisionHandlerInited)eeHandler.OnTick(); }
    [Rva(0xde98c0)] public override void OnProjectileStop() { base.OnProjectileStop();_ClearBuffs();validTargets.Clear();eeHandler.Clear(); }
    [Rva(0xdeb8c0)] public virtual void _RefreshSourceForCardUidTracking() { if(!_ShouldTrackSourceByCardUid() || projectile==null)return;var previous=m_charSource.isValid?m_charSource.Lock():null;var current=_GetCurrentLiveSource();if(current!=null && current!=previous)_RebindTargetOptionsToSource(current); }
    [Rva(0xdebb80)] public virtual bool _ShouldTrackSourceByCardUid() { return _trackSourceByCardUid && m_sourceCardUid!=0; }
    [Rva(0xdeb770)] public void _RebindTargetOptionsToSource(Character current) { { _targetOptions.Init(projectile.side, projectile.playerSide, current); m_layerMask = _targetOptions.GetLayerMask(); if (_targetValidator != null) _targetValidator.SetData(current, projectile.blackboard, true); } }
    [Rva(0xdeb5b0)] public void _InitSourceCardUidTracking(Projectile projectile) { { var c = projectile.source as Character; m_charSource = c != null ? ObjectPtr.Wrap(c) : default; m_sourceCardUid = c != null ? c.cardUid : 0u; } }
    [Rva(0xdeb080)] public Character _GetCurrentLiveSource() { { if (projectile == null) return null; if (m_sourceCardUid == 0) return projectile.source as Character; return ProjectileSourceTracker.GetCurrentLive(ref m_charSource, m_sourceCardUid); } }
    [Rva(0xde95e0)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start,target,projectile);validTargets.Clear();m_targetMap.Clear();
        _targetOptions.Init(projectile.side,projectile.playerSide,projectile.source);
        if(_targetValidator!=null)_targetValidator.SetData(projectile.source,projectile.blackboard,true);
        m_layerMask=_targetOptions.GetLayerMask();
        if(_trackSourceByCardUid)_InitSourceCardUidTracking(projectile);else{m_charSource=default;m_sourceCardUid=0;}
        _InitRangeFromProjectile(projectile);m_collisionHandlerInited=false;m_colliders.Clear();GetComponentsInChildren(m_colliders);
        if(!_onlyCheckHitWhenReachTarget)_InitCollisionHandler();else _EnableColliders(false); }
    [Rva(0xdeb250)] public virtual void _InitRangeFromProjectile(Projectile projectile) { throw new NoImpl(0xdeb250); }
    [Rva(0xde9540)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xde9540); }
    [Rva(0xdeb190)] public void _InitCollisionHandler() { m_collisionHandlerInited=true;eeHandler.Clear(); }
    [Rva(0xdeaf30)] public void _EnableColliders(bool enabled) { throw new NoImpl(0xdeaf30); }
    [Rva(0xdea390)] public virtual void _DealTargetTouched(Entity target, TargetMeta meta) { throw new NoImpl(0xdea390); }
    [Rva(0xdea2c0)] public virtual void _DealTargetLeft(Entity target, TargetMeta meta) { throw new NoImpl(0xdea2c0); }
    [Rva(0xdea080)] public void _ClearBuffs() { foreach(var kv in m_targetMap){var target=kv.Key.Lock();if(target!=null)target.RemoveBuffs(kv.Value.buffIds);}m_targetMap.Clear(); }
    [Rva(0xdebbf0)] public bool _VerifyTarget(Entity target) { throw new NoImpl(0xdebbf0); }
    [Rva(0xdebcf0)] public AuraHitBehaviour() { throw new NoImpl(0xdebcf0); }

    public partial class TargetMeta
    {
        public List<uint> buffIds;

        [Rva(0xdffb80)] public TargetMeta() { buffIds=new List<uint>(); }
    }
}
