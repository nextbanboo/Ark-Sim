using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ThreePartOneshotAnimation : AbilityStandard.Behaviour
{
    public string _beginAnim;
    public string _oneshotAnim;
    public string _endAnim;
    public bool _fixAnimWhenCooldownSlow;
    public bool _overrideDownAnimation;
    public AnimationBundle _down;
    public bool _faceToTarget;
    public float _minAnimScale;
    public float _maxAnimScale;
    public bool _onlyPlayBeginAnimWhenFirstAttack;
    public float m_animSpeed;
    public bool m_hasBeginAnim;
    public bool m_hasEndAnim;
    public CoroutineId m_coroutine;
    public AnimationBundle m_default;

    [Rva(0x1079870)] public override void Init(AbilityStandard ability) { throw new NoImpl(0x1079870); }
    [Rva(0x1079cd0)] public override void OnEvent(AbilityStandard.Event ev) { base.OnEvent(ev);if(ev==AbilityStandard.Event.ON_DETACHED)_ClearCoroutine(); }
    [Rva(0x10799e0)] public override void OnCastStart() { base.OnCastStart();var own=owner;if(_faceToTarget){var target=inputTarget.Value.Lock();own.FaceToTarget(target!=null?target.mapPosition:inputTarget.Key,false,false);}m_coroutine=BattleController.StartBattleCoroutine(this,new _DoPlayAnimation_d__21(0){__4__this=this,bundle=_GetAnimBundle()}); }
    [Rva(0x1079960)] public override void OnCastFinish(Ability.FinishReason reason) { base.OnCastFinish(reason);_ClearCoroutine(); }
    [Rva(0x1079d60)] public override bool UpdatePlaybackSpeed(AbilityStandard.UpdatePlaybackSpeedTiming timing, out float playbackSpeed) { float before=m_animSpeed;playbackSpeed=InitAnimation();if(_fixAnimWhenCooldownSlow && m_animSpeed < before && ability.isCasting)owner.UpdateAnimPlaybackSpeed(playbackSpeed);return true; }
    [Rva(0x10794d0)] public IEnumerator DoPlayAnimation(AnimationBundle bundle) { throw new NoImpl(0x10794d0); }
    [Rva(0x10795c0)] public float InitAnimation() { var b=_GetAnimBundle();float begin=0f; m_hasBeginAnim=(!_onlyPlayBeginAnimWhenFirstAttack||firstAttack) && owner.GetAnimationTime(b.beginAnim,out begin);m_hasEndAnim=owner.GetAnimationTime(b.endAnim,out float end);owner.GetAnimationTime(b.oneshotAnim,out float oneshot,out float anim);float scale=(float)ability.cooldown/(end+begin+oneshot);if(_minAnimScale>=0f&&scale<=_minAnimScale)scale=_minAnimScale;if(_maxAnimScale>=0f&&_maxAnimScale<=scale)scale=_maxAnimScale; m_animSpeed=1f/scale;return (1f/scale)*anim; }
    [Rva(0x107a020)] public AnimationBundle _GetAnimBundle() { return _overrideDownAnimation && (_faceToTarget?owner.faceDirection:owner.direction)==SharedConsts.Direction.DOWN ? _down : m_default; }
    [Rva(0x1079e80)] public bool _CheckDownAttack() { throw new NoImpl(0x1079e80); }
    [Rva(0x1079f30)] public void _ClearCoroutine() { if(!m_coroutine.isValid)return;BattleController.StopBattleCoroutine(this,m_coroutine);m_coroutine.coroutine=null;m_coroutine.simulatorId=CoroutineSimulator.InternalId.INVALID; }
    [Rva(0x107a160)] public ThreePartOneshotAnimation() { throw new NoImpl(0x107a160); }

    public partial struct AnimationBundle
    {
        public string beginAnim;
        public string oneshotAnim;
        public string endAnim;

    }

    public sealed partial class _DoPlayAnimation_d__21 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public ThreePartOneshotAnimation __4__this;
        public AnimationBundle bundle;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _DoPlayAnimation_d__21(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x107a1d0)] public bool MoveNext() { var b=__4__this;int state=__1__state;if(state==0){__1__state=-1;if(b.m_hasBeginAnim){__2__current=AsyncUtil.WaitForFixedSeconds(b.owner.PlayAnimation(bundle.beginAnim,true,b.m_animSpeed,false));__1__state=1;return true;}}else if(state==1)__1__state=-1;else if(state==2)__1__state=-1;else{if(state==3)__1__state=-1;return false;}if(state!=2&&!string.IsNullOrEmpty(bundle.oneshotAnim)){__2__current=AsyncUtil.WaitForFixedSeconds(b.owner.PlayAnimation(bundle.oneshotAnim,true,b.m_animSpeed,false));__1__state=2;return true;}if(!b.m_hasEndAnim)return false;__2__current=AsyncUtil.WaitForFixedSeconds(b.owner.PlayAnimation(bundle.endAnim,false,b.m_animSpeed,false));__1__state=3;return true; }
        [Rva(0x107a3a0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _DoPlayAnimation_d__21() { } // Placeholder: for subclasses and for loading snapshots
    }
}
