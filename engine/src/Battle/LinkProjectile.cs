using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class LinkProjectile : Projectile
{
    public LifeType _lifeTimeType;
    public float _lifeTime;
    public bool _getLifeTimeFromBB;
    public float _linkDuration;
    public bool _isSilenceable;
    public bool _keepHitTarget;
    public bool _splitDamage;
    public bool _dontHitInvincibleTarget;
    public int _maxHitTimes;
    public int m_maxHitTimes;
    public int m_curHitTimes;
    public FP m_linkDuration;
    public ObjectPtr<Entity> m_linkTarget;
    public bool m_isAttachedToTarget;
    public MeleeModifierSplitter m_damageSplitter;

    public FP linkDuration
    {
        [Rva(0x950420)] get { return m_linkDuration; }
    }
    public bool IsLifeTimeLimited
    {
        [Rva(0x9501e0)] get { return _lifeTimeType == LifeType.LIMITED; }
    }
    public ObjectPtr<Entity> linkTarget
    {
        [Rva(0x950480)] get { throw new NoImpl(0x950480); }
    }
    public bool isAttachedToTarget
    {
        [Rva(0x9503c0)] get { return m_isAttachedToTarget; }
        [Rva(0x950620)] set { m_isAttachedToTarget = value; }
    }
    public bool hasSplittedDamage
    {
        [Rva(0x950360)] get { return m_damageSplitter!=null; }
    }
    public override bool stopAfterMaxHit
    {
        [Rva(0x950560)] get { return false; }
    }
    public override bool stopAfterFirstHit
    {
        [Rva(0x950500)] get { return false; }
    }
    public override bool stopWhenSourceInvalid
    {
        [Rva(0x9505c0)] get { return true; }
    }
    public override bool alwaysHitTraceTargetInTheEnd
    {
        [Rva(0x950240)] get { return false; }
    }
    public override bool alwaysHitTraceTargetWhenReached
    {
        [Rva(0x9502a0)] get { return true; }
    }
    public override bool alwaysReachInTheEnd
    {
        [Rva(0x950300)] get { return false; }
    }
    [Rva(0x94f560)] public override float GetLifeTime() { if(_getLifeTimeFromBB && blackboard!=null)return blackboard.GetFloatOrDefault("projectile_life_time",0f,false);return Misc.GetLifeValue(_lifeTime,_lifeTimeType,(float)Consts.LARGE_TIME); }
    [Rva(0x94eae0)] public override int GetMaxHitNum() { return 1; }
    [Rva(0x94f390)] public override FP GetKeepAlreadyHitTime() { if(blackboard!=null && blackboard.TryGetFP("hit_interval",out var result))return result;if(m_maxHitTimes<0)return base.GetKeepAlreadyHitTime();return TSMath.Max((FP)0,m_maxHitTimes<2?m_linkDuration+(FP)1:m_linkDuration/(FP)(m_maxHitTimes-1)-(FP)0.01f); }
    [Rva(0x94fd90)] public override void OnReset() { m_isAttachedToTarget=false;m_linkTarget=(Entity)null;m_curHitTimes=0; }
    [Rva(0x94f940)] public override void OnInit(float initHeight) { m_linkDuration=(FP)_linkDuration;m_maxHitTimes=-1;if(blackboard!=null){m_linkDuration=blackboard.GetFpOrDefault("hit_duration",m_linkDuration,false);m_maxHitTimes=blackboard.GetIntOrDefault("hit_times",_maxHitTimes,false);}_InitDamageSplitter(); }
    [Rva(0x94fe40)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(_isSilenceable && m_source.isValid && m_source.Lock().isSilencedOrStunned)StopMe(); }
    [Rva(0x94fc80)] public override void OnProjectileBorn() { base.OnProjectileBorn();if(m_damageSplitter!=null)m_damageSplitter.m_cachedSplittedModifiers.Clear(); }
    [Rva(0x94f6c0)] public override void OnHitTarget(Entity target) { if(m_isAttachedToTarget && (!_keepHitTarget || m_linkTarget.Lock()!=target))return;if(_dontHitInvincibleTarget && target.isInvincible)return;
        if(m_maxHitTimes>=0 && m_curHitTimes>=m_maxHitTimes)return;++m_curHitTimes;
        if(hasSplittedDamage){m_damageSplitter.BeforeApply(m_source.Lock(),target,m_curHitTimes<2,traceTarget);base.OnHitTarget(target);m_source.Lock();m_damageSplitter.OnAfterApply();}else base.OnHitTarget(target);
        if(!m_isAttachedToTarget && !isStopped)BattleController.StartBattleCoroutine(this,DoLink(target)); }
    [Rva(0x94f2c0)] public virtual IEnumerator DoLink(Entity target) { return new _DoLink_d__46(0){__4__this=this,target=target}; }
    [Rva(0x94ff70)] public bool _InitDamageSplitter() { m_damageSplitter=null;if(!_splitDamage||m_maxHitTimes<1)return false;var list=_actionController.GetActionNodes(Event.ON_HIT_OBJECT);if(list==null)return false;if(!Torappu.Battle.Action.ActionUtil.TryFindFirst<Torappu.Battle.Action.Nodes.ApplyDamage>(list,out var damage))return false;m_damageSplitter=new MeleeModifierSplitter(new ModifierSplitter.Options{splitTimes=m_maxHitTimes});m_damageSplitter.Reset(list,damage);return true; }
    [Rva(0x950160)] public LinkProjectile() { throw new NoImpl(0x950160); }

    public sealed partial class _DoLink_d__46 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public LinkProjectile __4__this;
        public Entity target;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _DoLink_d__46(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x960f30)] public bool MoveNext()
        {
            int state = __1__state;
            LinkProjectile owner = __4__this;
            if (state != 0)
            {
                if (state == 1) __1__state = -1;
                return false;
            }
            __1__state = -1;
            owner.m_isAttachedToTarget = true;
            owner.m_linkTarget = ObjectPtr.Wrap(target);
            __2__current = Yields.sharedWaitForFixedUpdate;
            __1__state = 1;
            return true;
        }
        [Rva(0x961030)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _DoLink_d__46() { } // Placeholder: for subclasses and for loading snapshots
    }
}
