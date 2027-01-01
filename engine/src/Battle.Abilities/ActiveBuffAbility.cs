using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ActiveBuffAbility : EasyToStartAbility
{
    public BuffData[] _buffs;
    public bool _waitForCasting;
    public bool _updateLifetimeWhenSpellStart;
    public float _preDelay;
    public float _escapeTime;
    public bool _checkBuffEarlyFinish;
    public BuffData[] _passiveBuffs;
    public bool _ignoreInfiniteBuffCooldown;
    public bool _enableUpdateCooldown;
    public FP m_lifeTime;
    public List<ObjectPtr<Buff>> m_buffInsts;

    public override FP cooldown
    {
        [Rva(0xf87b50)] get { return m_lifeTime; }
    }
    public override FP escapeTime
    {
        [Rva(0xf87bb0)] get { throw new NoImpl(0xf87bb0); }
    }
    public override Category category
    {
        [Rva(0xf87af0)] get { return Category.ACTIVE; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0xf87d80)] get { return SelectTargetSource.FROM_OWNER; }
    }
    public override bool isAffecting
    {
        [Rva(0xf87c40)] get { return base.isAffecting || !m_cooldownTimer.isReady; }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0xf87a90)] get { return false; }
    }
    public override bool allowNoTarget
    {
        [Rva(0xf87a30)] get { return true; }
    }
    public override FP preDelay
    {
        [Rva(0xf87cf0)] get { return (FP)_preDelay; }
    }
    [Rva(0xf873e0)] public override void StopAffect() { base.StopAffect();var ent=owner;if(ent!=null)ent.RemoveBuffs(m_buffInsts);FinishIfNot((FinishReason)0,true);ResetCooldown(false); }
    [Rva(0xf86d00)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xf86dd0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xf87540)] public override void UpdateCooldown(FP newPeriod, bool waitFirstPeriod, bool keepPassedTime) { throw new NoImpl(0xf87540); }
    [Rva(0xf86d70)] public override IList<BuffData> GetPassiveBuffs() { return _passiveBuffs; }
    [Rva(0xf86c20)] public override IList<BuffData> GetActiveBuffs() { return _buffs; }
    [Rva(0xf87010)] public override IEnumerator OnWaitForPreDelay() { return new _OnWaitForPreDelay_d__33(0) { __4__this=this }; }
    [Rva(0xf86f60)] public override IEnumerator OnWaitForPostDelay() { return new _OnWaitForPostDelay_d__34(0) { __4__this=this }; }
    [Rva(0xf86b60)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options); SetLifeTime(_buffs); }
    [Rva(0xf870c0)] public override void Reset() { base.Reset(); m_buffInsts.Clear(); }
    [Rva(0xf86c80)] public override FP GetDuration() { return cooldown; }
    [Rva(0xf86e60)] public override bool OnSpellStart() { if (_updateLifetimeWhenSpellStart) SetLifeTime(_buffs); return DoOnSpellStart(_buffs); }
    [Rva(0xf87170)] public void SetLifeTime(BuffData[] buffs) { m_lifeTime = _enableUpdateCooldown ? blackboard.GetFpOrDefault("duration",FP.Zero,false) : FP.Zero; foreach(var buff in buffs) {var time=Buff.FetchDuration(buff,blackboard,null); if (MathUtil.Equals(time,Buff.INFINITY_TIME) && !_ignoreInfiniteBuffCooldown) { m_lifeTime=Consts.INFINITY_TIME; return; } m_lifeTime=TSMath.Max(m_lifeTime,time); } }
    [Rva(0xf868f0)] public bool DoOnSpellStart(BuffData[] buffs) { var target = owner; if (target == null) { FinishIfNot((FinishReason)2,false); return false; } m_buffInsts.Clear(); foreach (var data in buffs) { var buff = target.AddBuff(data,target,this,blackboard,null,null,null); if (buff!=null) m_buffInsts.Add(buff); } UpdateCooldown(true); OnEvent(Event.ON_SPELL_ON,false); return true; }
    [Rva(0xf86ee0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime); _ResetCooldownTimerIfNeeded(); }
    [Rva(0xf87730)] public void _ResetCooldownTimerIfNeeded() { if (!_checkBuffEarlyFinish || isCasting || !isAffecting) return; for (int i=0;i<m_buffInsts.Count;i++) if (m_buffInsts[i].isValid) return; m_cooldownTimer.Reset(false); }
    [Rva(0xf87620)] public bool _CheckNotAllFinished() { throw new NoImpl(0xf87620); }
    [Rva(0xf878f0)] public ActiveBuffAbility() { throw new NoImpl(0xf878f0); }
    [Rva(0xf83b70)] public IEnumerator __n__0() { throw new NoImpl(0xf83b70); }
    [Rva(0xf87500)] public IEnumerator __n__1() { throw new NoImpl(0xf87500); }

    public sealed partial class _OnWaitForPreDelay_d__33 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public ActiveBuffAbility __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForPreDelay_d__33(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xf9cea0)] public bool MoveNext() { switch(__1__state){case 0:__1__state=-1;if(!__4__this._waitForCasting){__2__current=Yields.sharedWaitForFixedUpdate;__1__state=1;}else{__2__current=new EasyToStartAbility._OnWaitForPreDelay_d__20(0){__4__this=__4__this};__1__state=2;}return true;case 1:case 2:__1__state=-1;break;}return false; }
        [Rva(0xf9cf90)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForPreDelay_d__33() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class _OnWaitForPostDelay_d__34 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public ActiveBuffAbility __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForPostDelay_d__34(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xf9c800)] public bool MoveNext() { var a=__4__this;switch(__1__state){case 0:__1__state=-1;if(!a._waitForCasting){__2__current=Yields.sharedWaitForFixedUpdate;__1__state=1;}else if(!a._checkBuffEarlyFinish){__2__current=new EasyToStartAbility._OnWaitForPostDelay_d__21(0){__4__this=a};__1__state=3;}else{var t=TSMath.Max(FP.Zero,a.m_cachedDuration-(BattleController.fixedPlayTime-a.m_realStartTime));__2__current=AsyncUtil.WaitWhileForFixedSeconds(new Func<bool>(a._CheckNotAllFinished),t);__1__state=2;}return true;case 1:case 2:case 3:__1__state=-1;break;}return false; }
        [Rva(0xf9ca30)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForPostDelay_d__34() { } // Placeholder: for subclasses and for loading snapshots
    }
}
