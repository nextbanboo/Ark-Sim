using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ThreePartChannelingAnimation : AbilityStandard.Behaviour
{
    public const float MAX_CHANNELING_TIME = 360f;
    public AnimationBundle _default;
    public bool _overrideDownAnimation;
    public AnimationBundle _down;
    public bool _overrideUpAnimation;
    public AnimationBundle _up;
    public bool _faceToFront;
    public bool _faceToDefault;
    public bool _waitForAttachFinishEvent;
    public bool _earlyFinishEndIdleAnimation;
    public bool _fireAttackFinishEvent;
    public bool _delayToFireAttackSkillEvent;
    public float _delaySecond;
    public bool _fireAnimEndEvent;
    public bool _dontPlayBeginAnimFromInterrupted;
    public bool _onlyPlayBeginAnimWhenFirstAttack;
    public bool _delayToAnimateEndAnimation;
    public float _delayToAnimateEndAnimationTime;
    public bool _playIdleAnimInTheEnd;
    public float m_beginAndEndAnimScale;
    public float m_loopTime;
    public FP m_earlyFinishLoopTime;
    public bool m_hasBeginAnim;
    public bool m_hasEndAnim;
    public bool m_receivedAttackFinishEvent;
    public bool m_recoverFromInterrupted;
    public CoroutineId m_coroutine;

    public bool waitForAttackFinishEvent
    {
        [Rva(0x1055a30)] get { return _waitForAttachFinishEvent; }
    }
    public bool fireAttackFinishEvent
    {
        [Rva(0x10559d0)] get { return _fireAttackFinishEvent; }
    }
    public bool delayToFireAttackSkillEvent
    {
        [Rva(0x1055970)] get { return _delayToFireAttackSkillEvent; }
    }
    public bool delayToAnimateEndAnimation
    {
        [Rva(0x1055910)] get { return _delayToAnimateEndAnimation; }
    }
    [Rva(0x1054ee0)] public override void OnEvent(AbilityStandard.Event ev) { base.OnEvent(ev);if((int)ev==1)_ClearCoroutine(); }
    [Rva(0x1054be0)] public override void OnCastStart() { base.OnCastStart();var e=owner;if(e!=null){if(_faceToFront)e.FaceToFront(false,false);else if(_faceToDefault)e.FaceToDirection(false,false);}m_recoverFromInterrupted=false;e.eventPool.On((Entity.Event)25,_OnStunned);e.eventPool.On((Entity.Event)26,_OnFrozen);e.eventPool.On((Entity.Event)33,_OnLevitate);m_coroutine=BattleController.StartBattleCoroutine(this,DoPlayAnimation(_GetAnimBundle())); }
    [Rva(0x1055730)] public void _OnStunned(object arg) { throw new NoImpl(0x1055730); }
    [Rva(0x1055420)] public void _OnFrozen(object arg) { throw new NoImpl(0x1055420); }
    [Rva(0x1055570)] public void _OnLevitate(object arg) { throw new NoImpl(0x1055570); }
    [Rva(0x10549d0)] public override void OnCastFinish(Ability.FinishReason reason) { base.OnCastFinish(reason);_ClearCoroutine();owner.eventPool.Remove((Entity.Event)25,_OnStunned);owner.eventPool.Remove((Entity.Event)26,_OnFrozen);owner.eventPool.Remove((Entity.Event)33,_OnLevitate); }
    [Rva(0x1054f80)] public override bool UpdatePlaybackSpeed(AbilityStandard.UpdatePlaybackSpeedTiming timing, out float playbackSpeed) { var b=_GetAnimBundle();float begin=0,bs=1,end=0,es=1;m_hasBeginAnim=(!_onlyPlayBeginAnimWhenFirstAttack||firstAttack)&&owner.GetAnimationTime(b.beginAnim,out begin,out bs);m_hasEndAnim=owner.GetAnimationTime(b.endAnim,out end,out es);float t=(float)((int)timing==2?ability.remainingTime:ability.cooldown);if(t<=end+begin){m_beginAndEndAnimScale=t/(end+begin);m_loopTime=0;}else{m_beginAndEndAnimScale=1;m_loopTime=(t-begin)-end;}playbackSpeed=(1f/m_beginAndEndAnimScale)*(es+bs)*.5f;return true; }
    [Rva(0x10548e0)] public IEnumerator DoPlayAnimation(AnimationBundle bundle) { return new _DoPlayAnimation_d__43(0){__4__this=this,bundle=bundle}; }
    [Rva(0x1055340)] public AnimationBundle _GetAnimBundle() { if(_overrideDownAnimation&&(int)owner.direction==2)return _down;if(_overrideUpAnimation&&(int)owner.direction==0)return _up;return _default; }
    [Rva(0x10556c0)] public void _OnReceiveAttackFinishEvent(object arg) { m_receivedAttackFinishEvent=true; }
    [Rva(0x1055240)] public void _ClearCoroutine() { if(m_coroutine.isValid){BattleController.StopBattleCoroutine(this,m_coroutine);m_coroutine.MarkInvalid();} }
    [Rva(0x1055880)] public ThreePartChannelingAnimation() { throw new NoImpl(0x1055880); }
    [Rva(0x1054f70)] public bool _DoPlayAnimation_b__43_0() { return !m_receivedAttackFinishEvent; }

    public partial struct AnimationBundle
    {
        public string beginAnim;
        public string loopAnim;
        public string endAnim;

    }

    public sealed partial class _DoPlayAnimation_d__43 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public ThreePartChannelingAnimation __4__this;
        public AnimationBundle bundle;
        public float _time_5__2;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _DoPlayAnimation_d__43(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x1059c70)] public bool MoveNext() { var h=__4__this;switch(__1__state){case 0:__1__state=-1;if(h._waitForAttachFinishEvent){h.m_receivedAttackFinishEvent=false;h.owner.eventPool.Once((Entity.Event)20,h._OnReceiveAttackFinishEvent);}if(h.m_hasBeginAnim&&(!h._dontPlayBeginAnimFromInterrupted||!h.m_recoverFromInterrupted)){__2__current=AsyncUtil.WaitForFixedSeconds(h.owner.PlayAnimation(bundle.beginAnim,true,1f/h.m_beginAndEndAnimScale,false));__1__state=h._dontPlayBeginAnimFromInterrupted?1:2;return true;}goto loop;case 1:case 2:__1__state=-1;goto loop;case 3:__1__state=-1;goto loopAnim;case 4:__1__state=-1;goto remove;case 5:__1__state=-1;h.m_earlyFinishLoopTime=BattleController.fixedPlayTime-h.m_earlyFinishLoopTime;goto remove;case 6:__1__state=-1;goto endAnim;case 7:__1__state=-1;if(h.owner!=null&&h.owner.eventPool!=null)h.owner.eventPool.Emit((Entity.Event)20,h.ability);__2__current=AsyncUtil.WaitForFixedSeconds(Math.Max(0f,_time_5__2-h._delaySecond));__1__state=8;return true;case 8:case 9:__1__state=-1;goto finish;default:return false;}loop:if(!(h.m_loopTime>0f||h._waitForAttachFinishEvent))goto attack;if(!string.IsNullOrEmpty(bundle.loopAnim)){if(h.m_recoverFromInterrupted){__2__current=AsyncUtil.WaitForFixedSeconds(BattleController.deltaPlayTime);__1__state=3;return true;}goto loopAnim;}goto wait;loopAnim:h.owner.PlayAnimation(bundle.loopAnim,false,1f,false);wait:if(!h._waitForAttachFinishEvent){__2__current=AsyncUtil.WaitForFixedSeconds(h.m_loopTime);__1__state=4;return true;}h.m_earlyFinishLoopTime=BattleController.fixedPlayTime;__2__current=AsyncUtil.WaitWhileForFixedSeconds(h._DoPlayAnimation_b__43_0,360f);__1__state=5;return true;remove:if(h._waitForAttachFinishEvent){h.owner.eventPool.Remove((Entity.Event)20,h._OnReceiveAttackFinishEvent);h.m_receivedAttackFinishEvent=false;}attack:if(h._fireAttackFinishEvent&&!h._delayToFireAttackSkillEvent)h.owner.eventPool.Emit((Entity.Event)20,h.ability);if(!h.m_hasEndAnim)goto finish;if(h._delayToAnimateEndAnimation){__2__current=AsyncUtil.WaitForFixedSeconds(h._delayToAnimateEndAnimationTime);__1__state=6;return true;}endAnim:_time_5__2=h.owner.PlayAnimation(bundle.endAnim,false,1f/h.m_beginAndEndAnimScale,false);if(!h._fireAttackFinishEvent||!h._delayToFireAttackSkillEvent){__2__current=AsyncUtil.WaitForFixedSeconds(_time_5__2);__1__state=9;return true;}h.owner.eventPool.Emit((Entity.Event)27,null);h.ability.PlayCheckPointSignal(null);__2__current=AsyncUtil.WaitForFixedSeconds(h._delaySecond);__1__state=7;return true;finish:if(h._fireAnimEndEvent)h.owner.eventPool.Emit((Entity.Event)21,null);if((h._earlyFinishEndIdleAnimation&&h.m_earlyFinishLoopTime<(FP)h.m_loopTime)||h._playIdleAnimInTheEnd)h.owner.PlayAnimation("Idle",false,1,false);return false; }
        [Rva(0x105a500)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _DoPlayAnimation_d__43() { } // Placeholder: for subclasses and for loading snapshots
    }
}
