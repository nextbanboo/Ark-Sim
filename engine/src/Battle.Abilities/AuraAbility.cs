using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AuraAbility : AbilityStandard, IAuraAbilityControl
{
    public const int TRIGGER_TICK = 10;
    public BuffData[] _buffs;
    public BuffData[] _passiveBuffs;
    public SelfOption _selfOption;
    public bool _removeBuffWhenTargetLeave;
    public bool _removeBuffWhenAbilityDetached;
    public bool _onlyAddBuffOnceForEachTarget;
    public string[] _effects;
    public bool _createEffectOnDummy;
    public TargetValidator _targetValidator;
    public bool _ignoreOwnerFakeDeath;
    public Range m_range;
    public int m_layerMask;
    public Dictionary<ObjectPtr<Entity>, TargetMeta> m_targetMap;
    public HashSet<ObjectPtr<Entity>> m_targetHashSet;
    public Collider2D[] m_colliders;
    public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_effects;
    public ITargetEnterExitHandler m_eeHandler;

    public virtual ITargetEnterExitHandler eeHandler
    {
        [Rva(0xfc6ad0)] get { return m_eeHandler ??= new TargetEnterExitHandler(new TargetEnterExitHandler.Options {periodTick=10,checkAndEnterFunc=_DoTargetCheckAndEnter,exitFunc=_DoTargetExit}); }
    }
    public override FP cooldown
    {
        [Rva(0xfc6a50)] get { return FP.Zero; }
    }
    public override Category category
    {
        [Rva(0xfc69f0)] get { return Category.PASSIVE; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0xfc6f00)] get { throw new NoImpl(0xfc6f00); }
    }
    public override IDrawableRange rangeToShow
    {
        [Rva(0xfc6e20)] get { throw new NoImpl(0xfc6e20); }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0xfc6990)] get { return false; }
    }
    public virtual bool preserveDisabledCollidersOnRestart
    {
        [Rva(0xfc6c80)] get { return false; }
    }
    public TargetValidator targetValidator
    {
        [Rva(0xfc6f60)] get { return _targetValidator; }
    }
    public Rigidbody2D rigidbody2D { get; set; }
    public float radius
    {
        [Rva(0xfc6ce0)] get { throw new NoImpl(0xfc6ce0); }
    }
    [Rva(0xfc5200)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xfc52d0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xfc5270)] public override IList<BuffData> GetPassiveBuffs() { return _passiveBuffs; }
    [Rva(0xfc51a0)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0xfc5d10)] public override IEnumerator OnWaitForPreDelay() { throw new NoImpl(0xfc5d10); }
    [Rva(0xfc5c80)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0xfc5c80); }
    [Rva(0xfc5da0)] public override void Reset() { base.Reset();if(m_range!=null)m_range.UpdateExtend(m_owner.Lock().abilityRangeForwardExtend); }
    [Rva(0xfc4d80)] public override void DoSetData(Entity owner, Options options) { throw new NoImpl(0xfc4d80); }
    [Rva(0xfc4290)] public override void DoAttach(Entity owner) { base.DoAttach(owner);_targetValidator.SetData(owner,blackboard,true);m_layerMask=_targetValidator.GetLayerMask();rigidbody2D.sleepMode=RigidbodySleepMode2D.NeverSleep;for(int i=0;i<m_colliders.Length;i++){if(m_colliders[i]!=null){m_colliders[i].enabled=false;m_colliders[i].enabled=true;}}eeHandler.Clear();if(_selfOption==SelfOption.INCLUDE && Layers.BelongToLayerMask(owner.gameObject,m_layerMask) && _targetValidator.VerifyOnlyMotionAndCategory(owner)){var meta=new TargetMeta();if(DealTargetTouched(owner,meta))m_targetMap[owner]=meta;}_ClearEffects();if(owner is Unit u && u.isDummy && !_createEffectOnDummy)return;if(_effects.Length==0)return;m_effects??=new();for(int i=0;i<_effects.Length;i++)m_effects.Add(BattleController.instance.CreateEffect(_effects[i],owner,owner,1f)); }
    [Rva(0xfc4910)] public override void DoDetach() { base.DoDetach();if(_removeBuffWhenAbilityDetached)foreach(var p in m_targetMap)if(BattleUtil.ValidAndAliveOrDying(p.Key))p.Key.Lock().RemoveBuffs(p.Value.buffIds);m_targetMap.Clear();m_targetHashSet.Clear();eeHandler.Clear();_ClearEffects();rigidbody2D.sleepMode=RigidbodySleepMode2D.StartAsleep;rigidbody2D.Sleep();for(int i=0;i<m_colliders.Length;i++)if(m_colliders[i]!=null)m_colliders[i].enabled=false; }
    [Rva(0xfc50f0)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0xfc50f0); }
    [Rva(0xfc5040)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xfc5040); }
    [Rva(0xfc5360)] public override void OnAbilityExtendUpdated(FP extend) { throw new NoImpl(0xfc5360); }
    [Rva(0xfc4140)] public virtual bool DealTargetTouched(Entity target, TargetMeta meta) { if (_selfOption==SelfOption.EXCLUDE && target==owner) return false; target.AddBuffsToIdList(meta.buffIds,_buffs,owner,this,blackboard,null,null); return true; }
    [Rva(0xfc4070)] public virtual void DealTargetLeft(Entity target, TargetMeta meta) { if(_removeBuffWhenTargetLeave){target.RemoveBuffs(meta.buffIds);meta.buffIds.Clear();} }
    [Rva(0xfc61f0)] public void _ClearEffects() { if(m_effects==null) return; for(int i=0;i<m_effects.Count;i++) if(m_effects[i].isValid) m_effects[i].Lock().FinishMe(false); m_effects.Clear(); }
    [Rva(0xfc63a0)] public bool _DoTargetCheckAndEnter(Entity target) { if(BattleController.isDeterministic && (owner==null || !owner.alive))return false; if(this==null || !target.alive || !VerifyTarget(target))return false; var meta=new TargetMeta(); if(DealTargetTouched(target,meta))m_targetMap[target]=meta;return true; }
    [Rva(0xfc6600)] public void _DoTargetExit(Entity target) { if(this!=null && target.aliveOrDying && m_targetMap.TryGetValue(target,out var meta)){DealTargetLeft(target,meta);m_targetMap.Remove(target);} }
    [Rva(0xfc6060)] public virtual bool VerifyTarget(Entity target) { bool ok=_targetValidator.Validate(target); if (!ok || !_onlyAddBuffOnceForEachTarget) return ok; if (m_targetHashSet.Contains(target)) return false; m_targetHashSet.Add(target); return ok; }
    [Rva(0xfc5600)] public void OnTriggerEnter2D(Collider2D collision) { if (!isAttached || (!owner.alive && !_ignoreOwnerFakeDeath) || !Layers.BelongToLayerMask(collision.gameObject,m_layerMask)) return; var target=collision.GetComponent<Entity>(); if(target!=null && target.alive && owner.mapLayer==target.mapLayer) eeHandler.OnTargetEnter(target,abilityUniqueId); }
    [Rva(0xfc5940)] public void OnTriggerExit2D(Collider2D collision) { if (!isAttached || (!owner.alive && !_ignoreOwnerFakeDeath) || !Layers.BelongToLayerMask(collision.gameObject,m_layerMask)) return; var target=collision.GetComponent<Entity>(); if(target!=null && target.aliveOrDying && owner.mapLayer==target.mapLayer) eeHandler.OnTargetExit(target,abilityUniqueId); }
    [Rva(0xfc3df0)] public override void Awake() { base.Awake();m_range=GetComponent<Range>();m_colliders=GetComponentsInChildren<Collider2D>();for(int i=0;i<m_colliders.Length;i++)m_colliders[i].enabled=false;rigidbody2D=GetComponent<Rigidbody2D>();rigidbody2D.sleepMode=(RigidbodySleepMode2D)2;rigidbody2D.Sleep(); }
    [Rva(0xfc5440)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(_targetValidator!=null)_targetValidator.OnTick(deltaTime);if(isAttached)eeHandler.OnTick(); }
    [Rva(0xfc5ea0)] public void RestartAuraBySideType(SideType sideType) { throw new NoImpl(0xfc5ea0); }
    [Rva(0xfc67e0)] public AuraAbility() { throw new NoImpl(0xfc67e0); }

    public enum SelfOption
    {
        DEFAULT = 0,
        INCLUDE = 1,
        EXCLUDE = 2,
    }

    public partial class TargetMeta
    {
        public List<uint> buffIds;

        [Rva(0xfcd650)] public TargetMeta() { buffIds=new(); }
    }

    public partial interface ITargetEnterExitHandler
    {
        void Clear();
        void OnTick();
        void OnTargetEnter(Entity target, uint abilityUniqueId);
        void OnTargetExit(Entity target, uint abilityUniqueId);
    }

    public partial class TargetEnterExitHandler : MultiEnterExitHandler<Entity>, ITargetEnterExitHandler
    {
        public Options m_options;
        public ListSet<ObjectPtr<Entity>> m_invalidTarget;
        public PeriodicTicker m_triggerTicker;
        public Action<Entity> m_doMultiEnter;
        public Action<Entity> m_doMultiExit;

        [Rva(0xfccb40)] public TargetEnterExitHandler(Options options) { m_invalidTarget=new();m_triggerTicker=new PeriodicTicker(10,false);m_options=options;m_triggerTicker=new PeriodicTicker(options.periodTick,false);m_doMultiEnter=DoMultiEnter;m_doMultiExit=DoMultiExit; }
        [Rva(0xfcc4a0)] public override void Clear() { base.Clear(); m_invalidTarget.Clear(); m_triggerTicker.m_tickCount=m_triggerTicker.m_tickPeriod; }
        [Rva(0xfcc670)] public void OnTargetEnter(Entity target, uint abilityUniqueId) { if(BattleController.hasInstance)BattleController.instance.TrigOrQueueFixedEntityEvent(target,abilityUniqueId,1000,m_doMultiEnter); }
        [Rva(0xfcc710)] public void OnTargetExit(Entity target, uint abilityUniqueId) { if(BattleController.hasInstance)BattleController.instance.TrigOrQueueFixedEntityEvent(target,abilityUniqueId,2000,m_doMultiExit); }
        [Rva(0xfcc7b0)] public void OnTick() { if (!m_triggerTicker.Tick()) return; m_triggerTicker.Next(); for(int i=m_invalidTarget.count-1;i>=0;--i) { if (m_invalidTarget.count-1<i) return; var x=m_invalidTarget[i].Lock(); if (x!=null && m_options.checkAndEnterFunc(x)) m_invalidTarget.Remove(x); } }
        [Rva(0xfcc520)] public override void OnRealEnter(Entity target) { if (!m_options.checkAndEnterFunc(target)) m_invalidTarget.Add(target); }
        [Rva(0xfcc5d0)] public override void OnRealExit(Entity target) { m_options.exitFunc(target);m_invalidTarget.Remove(target); }
        [Rva(0xfcc990)] public void _UpdateInvalidTarget() { throw new NoImpl(0xfcc990); }
        protected TargetEnterExitHandler() { } // Placeholder: for subclasses and for loading snapshots

        public partial struct Options
        {
            public int periodTick;
            public Func<Entity, bool> checkAndEnterFunc;
            public Action<Entity> exitFunc;

        }
    }
}
