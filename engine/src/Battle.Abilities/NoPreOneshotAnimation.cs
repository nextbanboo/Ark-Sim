using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class NoPreOneshotAnimation : AbilityStandard.Behaviour
{
    public string _animWithPre;
    public string _animNoPre;
    public string _endAnim;
    public float _maxAnimScale;
    public string m_anim;
    public CoroutineId m_coroutine;

    [Rva(0x104e080)] public override void OnEvent(AbilityStandard.Event ev) { base.OnEvent(ev);if((int)ev==1)_ClearCoroutine(); }
    [Rva(0x104df40)] public override void OnCastStart() { base.OnCastStart();m_coroutine=BattleController.StartBattleCoroutine(this,DoPlayAnimation()); }
    [Rva(0x104dec0)] public override void OnCastFinish(Ability.FinishReason reason) { base.OnCastFinish(reason);_ClearCoroutine(); }
    [Rva(0x104e100)] public override bool UpdatePlaybackSpeed(AbilityStandard.UpdatePlaybackSpeedTiming timing, out float playbackSpeed) { m_anim=firstAttack?_animWithPre:_animNoPre;owner.GetAnimationTime(m_anim,out float time,out float speed);float s=(float)ability.cooldown/time;if(_maxAnimScale>=0f&&_maxAnimScale<=s)s=_maxAnimScale;playbackSpeed=1f/s*speed;return true; }
    [Rva(0x104de10)] public IEnumerator DoPlayAnimation() { return new _DoPlayAnimation_d__10(0){__4__this=this}; }
    [Rva(0x104e2e0)] public void _ClearCoroutine() { if(!m_coroutine.isValid)return;BattleController.StopBattleCoroutine(this,m_coroutine);m_coroutine.MarkInvalid(); }
    [Rva(0x104e3d0)] public NoPreOneshotAnimation() { _maxAnimScale=-1f; }

    public sealed partial class _DoPlayAnimation_d__10 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public NoPreOneshotAnimation __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _DoPlayAnimation_d__10(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x10595f0)] public bool MoveNext() { var b=__4__this;if(__1__state==0){__1__state=-1;__2__current=AsyncUtil.WaitForFixedSeconds(b.owner.PlayAnimation(b.m_anim,true,b.playbackSpeed,false));__1__state=1;return true;}if(__1__state!=1)return false;__1__state=-1;if(!string.IsNullOrEmpty(b._endAnim))b.owner.PlayAnimation(b._endAnim,false,b.playbackSpeed,false);return false; }
        [Rva(0x1059780)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _DoPlayAnimation_d__10() { } // Placeholder: for subclasses and for loading snapshots
    }
}
