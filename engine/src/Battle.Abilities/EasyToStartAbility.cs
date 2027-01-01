using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public abstract partial class EasyToStartAbility : AbilityStandard
{
    public bool _waitForAttackEvent;
    public bool _interuptIfTargetDead;
    public ResetCooldownStrategy _resetCdStrategy;
    public FP m_cachedDuration;
    public bool m_receivedEvent;
    public FP m_realStartTime;
    public EventPool.EventCallbackDelegate m_onReceiveEventCb;
    public Func<bool> m_checkNotReceiveEventFunc;
    public Func<bool> m_checkNotReceiveEventAndTargetAliveFunc;
    public Func<bool> m_checkInputTargetValidAndAliveFunc;

    public bool waitForAttackEvent
    {
        [Rva(0xfcc440)] get { return _waitForAttackEvent; }
    }
    public abstract FP preDelay { get; }
    public virtual FP postDelay
    {
        [Rva(0xfcc320)] get { var time=m_cachedDuration-(BattleController.fixedPlayTime-m_realStartTime); return FP.Zero<=time ? time:FP.Zero; }
    }
    [Rva(0xfcb9c0)] public override void OnCastStart() { base.OnCastStart(); m_cachedDuration=GetDuration(); }
    [Rva(0xfcb920)] public override void OnCastEnd(FinishReason reason) { base.OnCastEnd(reason); if (_CheckNeedResetCooldown()) m_cooldownTimer.m_remainingTime=FP.Zero; }
    [Rva(0xfcbbc0)] public IEnumerator WaitForNextEvent(Entity.Event ev, FP maxWaitingTime) { return new _WaitForNextEvent_d__19(0){__4__this=this,ev=ev,maxWaitingTime=maxWaitingTime}; }
    [Rva(0xfcbb00)] public override IEnumerator OnWaitForPreDelay() { return new _OnWaitForPreDelay_d__20(0) { __4__this=this }; }
    [Rva(0xfcba50)] public override IEnumerator OnWaitForPostDelay() { return new _OnWaitForPostDelay_d__21(0) { __4__this=this }; }
    public abstract FP GetDuration();
    [Rva(0xfcbd30)] public bool _CheckNeedResetCooldown() { if (!MathUtil.Equals(m_cachedDuration,cooldown)) return false; switch(_resetCdStrategy) { case ResetCooldownStrategy.HALF_FRAME:return remainingTime < GlobalConsts.HALF_FIXED_DELTA_TIME_FP-MathUtil.FP_LARGE_EPS; case ResetCooldownStrategy.ONE_FRAME:return remainingTime < BattleController.deltaPlayTimeFP-MathUtil.FP_LARGE_EPS; case ResetCooldownStrategy.EPSILON:return remainingTime<FP.Zero+MathUtil.FP_LARGE_EPS; default:return false; } }
    [Rva(0xfcc040)] public void _EnsureWaitCallbacks() { if (m_onReceiveEventCb!=null) return; m_onReceiveEventCb=_OnReceiveEvent; m_checkNotReceiveEventFunc=_CheckNotReceiveEvent; m_checkNotReceiveEventAndTargetAliveFunc=_CheckNotReceiveEventAndTargetAlive; m_checkInputTargetValidAndAliveFunc=_CheckInputTargetValidAndAlive; }
    [Rva(0xfcc210)] public void _OnReceiveEvent(object arg) { m_receivedEvent=true; }
    [Rva(0xfcbfe0)] public bool _CheckNotReceiveEvent() { return !m_receivedEvent; }
    [Rva(0xfcbf40)] public bool _CheckNotReceiveEventAndTargetAlive() { throw new NoImpl(0xfcbf40); }
    [Rva(0xfcbca0)] public bool _CheckInputTargetValidAndAlive() { throw new NoImpl(0xfcbca0); }
    [Rva(0xfcc280)] public EasyToStartAbility() { throw new NoImpl(0xfcc280); }

    public enum ResetCooldownStrategy
    {
        NONE = 0,
        HALF_FRAME = 1,
        ONE_FRAME = 2,
        EPSILON = 3,
    }

    public sealed partial class _WaitForNextEvent_d__19 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public EasyToStartAbility __4__this;
        public Entity.Event ev;
        public FP maxWaitingTime;
        public Entity _owner_5__2;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _WaitForNextEvent_d__19(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xfce6b0)] public bool MoveNext() { var a=__4__this;switch(__1__state){case 0:__1__state=-1;_owner_5__2=a.owner;if(_owner_5__2==null){__2__current=Yields.sharedWaitForFixedUpdate;__1__state=1;return true;}a._EnsureWaitCallbacks();a.m_receivedEvent=false;_owner_5__2.eventPool.Once(ev,a.m_onReceiveEventCb);if(!a._interuptIfTargetDead){__2__current=AsyncUtil.WaitWhileForFixedSeconds(a.m_checkNotReceiveEventFunc,maxWaitingTime);__1__state=3;}else{__2__current=AsyncUtil.WaitWhileForFixedSeconds(a.m_checkNotReceiveEventAndTargetAliveFunc,maxWaitingTime);__1__state=2;}return true;case 1:__1__state=-1;break;case 2:case 3:__1__state=-1;_owner_5__2.eventPool.Remove(ev,a.m_onReceiveEventCb);a.m_receivedEvent=false;break;}return false; }
        [Rva(0xfce910)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _WaitForNextEvent_d__19() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class _OnWaitForPreDelay_d__20 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public EasyToStartAbility __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForPreDelay_d__20(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xfcde30)] public bool MoveNext() { var a=__4__this; switch(__1__state){case 0: __1__state=-1; a.m_realStartTime=BattleController.fixedPlayTime; if(a.waitForAttackEvent){__2__current=new _WaitForNextEvent_d__19(0){__4__this=a,ev=(Entity.Event)19,maxWaitingTime=a.m_cachedDuration};__1__state=3;}else if(!a._interuptIfTargetDead){__2__current=AsyncUtil.WaitForFixedSeconds(a.preDelay);__1__state=2;}else{a._EnsureWaitCallbacks();__2__current=AsyncUtil.WaitWhileForFixedSeconds(a.m_checkInputTargetValidAndAliveFunc,a.preDelay);__1__state=1;}return true;case 1:case 2:case 3:__1__state=-1;break;}return false; }
        [Rva(0xfce040)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForPreDelay_d__20() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class _OnWaitForPostDelay_d__21 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public EasyToStartAbility __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForPostDelay_d__21(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xfcd6e0)] public bool MoveNext() { switch (__1__state) { case 0:__1__state=-1; __2__current=AsyncUtil.WaitForFixedSeconds(__4__this.postDelay); __1__state=1; return true; case 1:__1__state=-1;break; } return false; }
        [Rva(0xfcd780)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForPostDelay_d__21() { } // Placeholder: for subclasses and for loading snapshots
    }
}
