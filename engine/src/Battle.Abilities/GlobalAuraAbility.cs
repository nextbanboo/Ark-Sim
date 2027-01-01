using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class GlobalAuraAbility : AbilityStandard, IAuraAbilityControl
{
    public const int TRIGGER_TICK = 30;
    public TargetValidator _targetValidator;
    public BuffData[] _buffs;
    public BuffData[] _passiveBuffs;
    public AuraAbility.SelfOption _selfOption;
    public bool _removeBuffWhenAbilityDetached;
    public bool _removeBuffIncludeReborning;
    public bool _onlyDetactTargetWhenStarted;
    public bool _onlyDetectCurrentMapLayer;
    public bool _listenUnitRebornEvent;
    public bool _tryRemoveBuffFirstWhenReborn;
    public bool _useDurableRallyPointLikeSwitch;
    public bool _forceRemoveAllBuffsByKey;
    public string[] _effects;
    public bool _forceTick;
    public bool _excludeReborningEntity;
    public float _interval;
    public bool _clearBuffsWhenDisappear;
    public Dictionary<ObjectPtr<Entity>, List<uint>> m_targetMap;
    public List<ObjectPtr<Entity>> m_targetList;
    public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_effects;
    public PeriodicTicker m_triggerTicker;
    public PeriodicTimer m_tickTimer;
    public List<ObjectPtr<Entity>> m_sharedTargetList;

    public override FP cooldown
    {
        [Rva(0xfddd40)] get { return FP.Zero; }
    }
    public override Category category
    {
        [Rva(0xfddce0)] get { throw new NoImpl(0xfddce0); }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0xfdde80)] get { throw new NoImpl(0xfdde80); }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0xfddc80)] get { return false; }
    }
    public bool removeBuffWhenAbilityDetached
    {
        [Rva(0xfdde20)] get { return _removeBuffWhenAbilityDetached; }
    }
    public bool forceTick
    {
        [Rva(0xfdddc0)] get { return _forceTick; }
    }
    [Rva(0xfdb520)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xfdb5f0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xfdb590)] public override IList<BuffData> GetPassiveBuffs() { return _passiveBuffs; }
    [Rva(0xfdb4c0)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0xfdb950)] public override IEnumerator OnWaitForPreDelay() { throw new NoImpl(0xfdb950); }
    [Rva(0xfdb8c0)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0xfdb8c0); }
    [Rva(0xfdb680)] public void OnDestroy() { throw new NoImpl(0xfdb680); }
    [Rva(0xfdb1d0)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);_targetValidator.SetData(owner,blackboard,false);if(_forceTick)m_tickTimer.Reset((FP)_interval,false);else m_tickTimer.MarkInvalid(); }
    [Rva(0xfda770)] public override void DoAttach(Entity owner) { base.DoAttach(owner);_ClearEffects();if(_effects.Length!=0){m_effects??=new();foreach(var fx in _effects)m_effects.Add(BattleController.instance.CreateEffect(fx,owner,owner,1f));}var units=BattleController.instance.unitManager.allUnits;for(int i=0;i<units.count;i++)DealTarget(units[i]);var ep=BattleController.instance.eventPool;ep.On(BattleEvent.ON_UNIT_BORN,_OnUnitBornOrRallyPointReborn);ep.On(BattleEvent.ON_RALLYPOINT_REBORN,_OnUnitBornOrRallyPointReborn);ep.On(BattleEvent.ON_RALLYPOINT_DEAD,_OnRallyPointDead);ep.On(BattleEvent.ON_RALLYPOINTLIKE_SWITCH,_OnRallyPointLikeSwitch);if(_listenUnitRebornEvent)ep.On(BattleEvent.ON_UNIT_REBORN,_OnUnitBornOrRallyPointReborn);if(_onlyDetectCurrentMapLayer)owner.eventPool.On(Entity.Event.ON_MAP_LAYER_CHANGED,_OnMapLayerChanged);if(_clearBuffsWhenDisappear)owner.eventPool.On(Entity.Event.ON_APPEAR_OR_DISAPPEAR,_OnDisappearChanged); }
    [Rva(0xfdadc0)] public override void DoDetach() { base.DoDetach();_ClearBuffs();_ClearEffects();var ep=BattleController.instance.eventPool;ep.Remove(BattleEvent.ON_UNIT_BORN,_OnUnitBornOrRallyPointReborn);ep.Remove(BattleEvent.ON_RALLYPOINT_REBORN,_OnUnitBornOrRallyPointReborn);ep.Remove(BattleEvent.ON_RALLYPOINT_DEAD,_OnRallyPointDead);ep.Remove(BattleEvent.ON_RALLYPOINTLIKE_SWITCH,_OnRallyPointLikeSwitch);if(_listenUnitRebornEvent)ep.Remove(BattleEvent.ON_UNIT_REBORN,_OnUnitBornOrRallyPointReborn);if(_onlyDetectCurrentMapLayer)owner.eventPool.Remove(Entity.Event.ON_MAP_LAYER_CHANGED,_OnMapLayerChanged);if(_clearBuffsWhenDisappear)owner.eventPool.Remove(Entity.Event.ON_APPEAR_OR_DISAPPEAR,_OnDisappearChanged); }
    [Rva(0xfdb410)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0xfdb410); }
    [Rva(0xfdb360)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xfdb360); }
    [Rva(0xfdbd70)] public void _ClearBuffs()
    {
        if (CollectionExtensions.SafeCount(m_sharedTargetList) > 0)
        {
            DLog.LogError(LogChannel.BATTLE, "GlobalAuraAbility::_ClearBuffs: s_sharedTargetList is not empty!");
            m_sharedTargetList.Clear();
        }
        if (_removeBuffWhenAbilityDetached)
        {
            foreach (var pair in m_targetMap) m_sharedTargetList.Add(pair.Key);
            if (_forceRemoveAllBuffsByKey)
            {
                foreach (var target in m_sharedTargetList)
                {
                    if (!m_targetMap.ContainsKey(target) || !BattleUtil.ValidAndAliveOrDying(target)) continue;
                    for (int i = 0; i < CollectionExtensions.SafeCount(_buffs); ++i)
                        target.Lock().buffContainer.DecStackCntBuffsOrMarkFinish(_buffs[i].buffKey, true, 1, null);
                }
            }
            else
            {
                foreach (var target in m_sharedTargetList)
                {
                    if (!m_targetMap.TryGetValue(target, out var ids)) continue;
                    if (!_removeBuffIncludeReborning)
                    {
                        if (BattleUtil.ValidAndAliveOrDying(target)) target.Lock().RemoveBuffs(ids);
                    }
                    else
                    {
                        var entity = target.Lock();
                        if (entity != null && entity.isValid && entity.isStateRunning) entity.RemoveBuffs(ids);
                    }
                }
            }
        }
        m_targetMap.Clear();
        m_targetList.Clear();
        m_sharedTargetList.Clear();
    }
    [Rva(0xfdc980)] public void _OnMapLayerChanged(object arg) { throw new NoImpl(0xfdc980); }
    [Rva(0xfdc8c0)] public void _OnDisappearChanged(object arg) { throw new NoImpl(0xfdc8c0); }
    /// <summary>Whether it is in m_targetMap. The key is a struct and the dictionary boxes on every comparison, so scan the keys by reference first</summary>
    bool _Holds(Entity target) { if (m_targetMap.Count == 0) return false; ObjectPtr<Entity> p = target; foreach (var k in m_targetMap.Keys) if (ReferenceEquals(k.obj, target) && k == p) return true; return m_targetMap.ContainsKey(p); }
    [Rva(0xfda480)] public virtual bool DealTarget(Entity target) { if(target==null||!target.alive||_Holds(target)||!VerityTarget(target)||(_selfOption==AuraAbility.SelfOption.EXCLUDE&&target==owner))return false;var ids=new List<uint>();target.AddBuffsToIdList(ids,_buffs,owner,this,blackboard,null,null);m_targetMap.Add(target,ids);m_targetList.Add(target);return true; }
    [Rva(0xfdcf80)] public void _OnUnitBornOrRallyPointReborn(object arg) {
        var entity = arg as Entity;
        if (_onlyDetactTargetWhenStarted && entity != owner) return;
        if (_tryRemoveBuffFirstWhenReborn && m_targetMap.TryGetValue(entity, out var ids))
        {
            entity.RemoveBuffs(ids);
            m_targetMap.Remove(entity);
            m_targetList.Remove(entity);
        }
        DealTarget(arg as Entity);
    }
    [Rva(0xfdcac0)] public void _OnRallyPointDead(object arg) { throw new NoImpl(0xfdcac0); }
    [Rva(0xfdcd00)] public void _OnRallyPointLikeSwitch(object arg) { var t=arg as Entity;if(_onlyDetactTargetWhenStarted&&t!=owner)return;if(_useDurableRallyPointLikeSwitch)return;if(m_targetMap.TryGetValue(t,out var ids)){t.RemoveBuffs(ids);m_targetMap.Remove(t);m_targetList.Remove(t);}DealTarget(t); }
    [Rva(0xfdc710)] public void _ClearEffects() { if(m_effects==null)return;for(int i=0;i<m_effects.Count;i++)if(m_effects[i].isValid)m_effects[i].Lock().FinishMe(false);m_effects.Clear(); }
    [Rva(0xfdd270)] public void _UpdateTargetMap() { throw new NoImpl(0xfdd270); }
    [Rva(0xfdd620)] public void _UpdateTargets() { for(int i=(m_targetList?.Count??0)-1;i>=0;i--){var p=m_targetList[i];if(!BattleUtil.ValidAndAlive(p)){m_targetMap.Remove(p);m_targetList.Remove(p);}else{var t=p.Lock();if(!VerityTarget(t)){if(m_targetMap.TryGetValue(t,out var ids))t.RemoveBuffs(ids);m_targetMap.Remove(t);m_targetList.Remove(t);}}}var units=BattleController.instance.unitManager.allUnits;for(int i=units.count-1;i>=0;i--)DealTarget(units[i]); }
    [Rva(0xfdbb50)] public virtual bool VerityTarget(Entity target) { if(_excludeReborningEntity&&(target is not Unit unit||unit.isInRebornState))return false;return target!=null&&owner!=null&&target.mapLayer==owner.mapLayer&&_targetValidator.Validate(target); }
    [Rva(0xfdb720)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(BattleController.instance.isOnline && isAttached && m_triggerTicker.Tick()){m_triggerTicker.Next();_UpdateTargetMap();}if(m_tickTimer.isValid && m_tickTimer.Update(deltaTime)){m_tickTimer.Next();_UpdateTargets();} }
    [Rva(0xfdb9e0)] public void RestartAuraBySideType(SideType sideType) { throw new NoImpl(0xfdb9e0); }
    [Rva(0xfdda10)] public GlobalAuraAbility() { throw new NoImpl(0xfdda10); }
}
