using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// Nested class added in the second skeleton revision

partial class Enemy
{
    partial class States
    {
        public partial class FreezeState : BasicState, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
        {
            public UnitAnimator.CurrentAniState m_animatorState;

            public long attributeMask
            {
                [Rva(0xb10030)] get { return 0; }
            }
            public long abnormalFlagMask
            {
                [Rva(0xb0ff70)] get { return 0x800; }
            }
            public long abnormalImmuneMask
            {
                [Rva(0xb0ffd0)] get { return 0; }
            }
            public long abnormalAntiMask
            {
                [Rva(0xb0fe50)] get { return 0; }
            }
            public long abnormalComboMask
            {
                [Rva(0xb0ff10)] get { return 0; }
            }
            public long abnormalComboImmuneMask
            {
                [Rva(0xb0feb0)] get { return 0; }
            }
            [Rva(0xb0f770)] public bool GetValue(AttributeType attributeType, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { addition = multiplier = finalAddition = finalScaler = (FP)0; return false; }
            [Rva(0xb0f850)] public override void OnEnter(int lastState) { m_animatorState = data.animator.GetCurrentAniState(); data.animator.Stop(); data.EmitEvent(Entity.Event.ON_FROZEN, data.isFrozen); data.attributes.AddModifier(this); }
            [Rva(0xb0fc10)] public override void OnTick(FP deltaTime) { if (data.isActuallyLevitate) SwitchState(State.LEVITATE); else if (data.isStunned) SwitchState(State.STUN); else if (!data.isFrozen) SwitchState(data.isPalsying ? State.PALSY : State.DEFAULT); }
            [Rva(0xb0fa70)] public override void OnExit(int newState) { data.EmitEvent(Entity.Event.ON_FROZEN, data.isFrozen); if (!string.IsNullOrEmpty(m_animatorState.animKey)) data.animator.PlayAnimation(m_animatorState.animKey, false, m_animatorState.playSpeed); data.attributes.RemoveModifier(this); }
            [Rva(0xb0f6b0)] public override bool CheckSwitchOut(int nextState) { return !data.isFrozen || ((uint)nextState <= 14u && ((0x4330u >> nextState) & 1u) != 0) || nextState == 10; }
            [Rva(0xb0fda0)] public FreezeState() { throw new NoImpl(0xb0fda0); }
        }

        public partial class LevitateState : BasicState, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
        {
            public static float RAISE_HEIGHT_OFFSET;
            public static float RAISE_SHAKE_DEFAULT_TIME;
            public static float SHAKE_DELAY_TIME;
            public static Vector3 SHAKE_STRENGTH;
            public DG.Tweening.Tween m_tween;
            public Vector3 m_beforePos;

            public long attributeMask
            {
                [Rva(0xb11dc0)] get { return 0; }
            }
            public long abnormalFlagMask
            {
                [Rva(0xb11ce0)] get { return 0x908; }
            }
            public long abnormalImmuneMask
            {
                [Rva(0xb11d50)] get { return 0; }
            }
            public long abnormalAntiMask
            {
                [Rva(0xb11b90)] get { return 0; }
            }
            public long abnormalComboMask
            {
                [Rva(0xb11c70)] get { return 0; }
            }
            public long abnormalComboImmuneMask
            {
                [Rva(0xb11c00)] get { return 0; }
            }
            [Rva(0xb11130)] public bool GetValue(AttributeType attributeType, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { throw new NoImpl(0xb11130); }
            [Rva(0xb11230)] public override void OnEnter(int lastState) { throw new NoImpl(0xb11230); }
            [Rva(0xb11640)] public override void OnTick(FP deltaTime) { throw new NoImpl(0xb11640); }
            [Rva(0xb11440)] public override void OnExit(int newState) { throw new NoImpl(0xb11440); }
            [Rva(0xb11060)] public override bool CheckSwitchOut(int nextState) { throw new NoImpl(0xb11060); }
            [Rva(0xb117a0)] public void _PlayAnimation() { throw new NoImpl(0xb117a0); }
            [Rva(0xb11ac0)] public LevitateState() { throw new NoImpl(0xb11ac0); }
            static LevitateState() { } // .cctor 0xb11a30: static data is imported from original memory
        }

        public partial class DisappearState : BasicState, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
        {
            public const float DISAPPEAR_TIME = 0.300000012f;
            public const float APPEAR_TIME = 0.300000012f;
            public CoroutineId m_coroutine;
            public bool m_originalColliderEnable;
            public DG.Tweening.Tween m_disappearTween;

            public long attributeMask
            {
                [Rva(0xb08760)] get { return 0; }
            }
            public long abnormalFlagMask
            {
                [Rva(0xb086a0)] get { return 0x128; }
            }
            public long abnormalImmuneMask
            {
                [Rva(0xb08700)] get { return 0; }
            }
            public long abnormalAntiMask
            {
                [Rva(0xb08580)] get { return 0; }
            }
            public long abnormalComboMask
            {
                [Rva(0xb08640)] get { return 0; }
            }
            public long abnormalComboImmuneMask
            {
                [Rva(0xb085e0)] get { return 0; }
            }
            [Rva(0xb07850)] public bool GetValue(AttributeType attribute, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { finalScaler=finalAddition=multiplier=addition=(FP)0;return false; }
            [Rva(0xb07930)] public override void OnEnter(int lastState) { data.attributes.AddModifier(this);m_coroutine=BattleController.StartBattleCoroutine(data,_DoDisappear()); }
            [Rva(0xb07af0)] public override void OnExit(int newState) { if(m_coroutine.isValid){BattleController.StopBattleCoroutine(data,m_coroutine);m_coroutine.MarkInvalid();}data.attributes.RemoveModifier(this);_DoAppear(); }
            [Rva(0xb07c70)] public override void OnTick(FP deltaTime) { if(!data.isDisappeared)SwitchState(State.DEFAULT); }
            [Rva(0xb08300)] public IEnumerator _DoDisappear() { return new __DoDisappear_d__21(0){__4__this=this}; }
            [Rva(0xb07d40)] public void _DoAppear() { var d=new __c__DisplayClass22_0{__4__this=this};GameObjectUtil.SetActiveIfNecessary(data.gameObject,true);d.baseColor=data.GetBodyColor();
                if(data.disableAppearTweenColor)_InterruptDisappearTweenIfNot();
                else
                {
                    data.color=new Color(0f,0f,0f,1f);
                    var s=DG.Tweening.DOTween.Sequence();
                    __c.__9__22_0??=__c.__9.__DoAppear_b__22_0;
                    s=DG.Tweening.TweenSettingsExtensions.Append(s,DG.Tweening.DOTween.To(__c.__9__22_0,d.__DoAppear_b__1,1f,0.15f));
                    __c.__9__22_2??=__c.__9.__DoAppear_b__22_2;
                    s=DG.Tweening.TweenSettingsExtensions.Append(s,DG.Tweening.DOTween.To(__c.__9__22_2,d.__DoAppear_b__3,1f,0.15f));
                    BattleUtil.Deprecated_PlayTweenInBattle(DG.Tweening.TweenSettingsExtensions.SetTarget(s,this));
                }
                data.disableAppearTweenColor=false; }
            [Rva(0xb083b0)] public void _InterruptDisappearTweenIfNot() { DG.Tweening.TweenExtensions.Kill(m_disappearTween,true);var c=data.GetBodyColor();c.a=1f;data.color=c; }
            [Rva(0xb084d0)] public DisappearState() { }

            public sealed partial class __c
            {
                public static __c __9;
                public static DG.Tweening.Core.DOGetter<float> __9__21_0;
                public static DG.Tweening.Core.DOGetter<float> __9__21_2;
                public static DG.Tweening.Core.DOGetter<float> __9__22_0;
                public static DG.Tweening.Core.DOGetter<float> __9__22_2;

                static __c() { } // .cctor 0xb18220: static data is imported from original memory
                [Rva(0x52acc0)] public __c() { }
                [Rva(0xaffaa0)] public float __DoDisappear_b__21_0() { return 1f; }
                [Rva(0xaffaa0)] public float __DoDisappear_b__21_2() { return 1f; }
                [Rva(0x55cce0)] public float __DoAppear_b__22_0() { return 0f; }
                [Rva(0x55cce0)] public float __DoAppear_b__22_2() { return 0f; }
            }

            public sealed partial class __c__DisplayClass21_0
            {
                public Color baseColor;
                public DisappearState __4__this;

                [Rva(0x52acc0)] public __c__DisplayClass21_0() { }
                [Rva(0xb17130)] public void __DoDisappear_b__1(float val) { __4__this.data.animator.color=new Color(baseColor.r*val,baseColor.g*val,baseColor.b*val,baseColor.a); }
                [Rva(0xb17260)] public void __DoDisappear_b__3(float val) { __4__this.data.animator.color=new Color(0f,0f,0f,val*baseColor.a); }
            }

            public sealed partial class __c__DisplayClass22_0
            {
                public Color baseColor;
                public DisappearState __4__this;

                [Rva(0x52acc0)] public __c__DisplayClass22_0() { }
                [Rva(0xb17350)] public void __DoAppear_b__1(float val) { __4__this.data.animator.color=new Color(0f,0f,0f,val*baseColor.a); }
                [Rva(0xb17440)] public void __DoAppear_b__3(float val) { __4__this.data.animator.color=new Color(baseColor.r*val,baseColor.g*val,baseColor.b*val,baseColor.a); }
            }

            public sealed partial class __DoDisappear_d__21 : IEnumerator<object>, IEnumerator, IDisposable
            {
                public int __1__state;
                public object __2__current;
                public DisappearState __4__this;

                object IEnumerator<object>.Current { get => __2__current; }
                object IEnumerator.Current { get => __2__current; }
                [Rva(0x552860)] public __DoDisappear_d__21(int __1__state) { this.__1__state = __1__state; }
                [Rva(0x527f60)] void IDisposable.Dispose() { }
                [Rva(0xb18320)] public bool MoveNext()
                {
                    var t=__4__this;
                    if(__1__state==0)
                    {
                        __1__state=-1;
                        var d=new __c__DisplayClass21_0{__4__this=t};d.baseColor=t.data.animator.color;
                        var s=DG.Tweening.DOTween.Sequence();
                        __c.__9__21_0??=__c.__9.__DoDisappear_b__21_0;
                        s=DG.Tweening.TweenSettingsExtensions.Append(s,DG.Tweening.DOTween.To(__c.__9__21_0,d.__DoDisappear_b__1,0f,0.15f));
                        __c.__9__21_2??=__c.__9.__DoDisappear_b__21_2;
                        s=DG.Tweening.TweenSettingsExtensions.Append(s,DG.Tweening.DOTween.To(__c.__9__21_2,d.__DoDisappear_b__3,0f,0.15f));
                        t.m_disappearTween=BattleUtil.Deprecated_PlayTweenInBattle(DG.Tweening.TweenSettingsExtensions.SetTarget(s,t));
                        __2__current=AsyncUtil.WaitForFixedSeconds(0.3f);__1__state=1;return true;
                    }
                    if(__1__state!=1)return false;
                    __1__state=-1;DG.Tweening.TweenExtensions.Kill(t.m_disappearTween,true);GameObjectUtil.SetActiveIfNecessary(t.data.gameObject,false);return false;
                }
                [Rva(0xb187d0)] void IEnumerator.Reset() { throw new NotSupportedException(); }
            }
        }

        public partial class BlinkState : BasicState, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
        {
            public const float BLINK_BEGIN_TIME = 0.25f;
            public const float BLINK_END_TIME = 0.25f;
            public CoroutineId m_coroutine;

            public long attributeMask
            {
                [Rva(0xb02d60)] get { return 0; }
            }
            public long abnormalFlagMask
            {
                [Rva(0xb02ca0)] get { return 0x128; }
            }
            public long abnormalImmuneMask
            {
                [Rva(0xb02d00)] get { return 0; }
            }
            public long abnormalAntiMask
            {
                [Rva(0xb02b80)] get { return 0; }
            }
            public long abnormalComboMask
            {
                [Rva(0xb02c40)] get { return 0; }
            }
            public long abnormalComboImmuneMask
            {
                [Rva(0xb02be0)] get { return 0; }
            }
            [Rva(0xb025d0)] public bool GetValue(AttributeType attribute, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { throw new NoImpl(0xb025d0); }
            [Rva(0xb026b0)] public override void OnEnter(int lastState) { throw new NoImpl(0xb026b0); }
            [Rva(0xb02870)] public override void OnExit(int newState) { throw new NoImpl(0xb02870); }
            [Rva(0xb02550)] public override bool CheckSwitchOut(int nextState) { throw new NoImpl(0xb02550); }
            [Rva(0xb02a20)] public IEnumerator _PlayAnimation() { throw new NoImpl(0xb02a20); }
            [Rva(0xb02ad0)] public BlinkState() { throw new NoImpl(0xb02ad0); }
        }

        public partial class RebornState : BasicState, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
        {
            public FP m_remainingTime;
            public RebornData m_data;
            public ITweenHandler m_tween;
            public bool m_rebornAfterWave;
            public int m_rebornAfterWaveCnt;
            public int m_currentWaveCnt;
            public List<Torappu.Battle.Effects.Effect> m_effectList;
            public FP m_recoverStartHp;

            public long attributeMask
            {
                [Rva(0xb15820)] get { return 0; }
            }
            public long abnormalFlagMask
            {
                [Rva(0xb15760)] get { return 0x128; }
            }
            public long abnormalImmuneMask
            {
                [Rva(0xb157c0)] get { return 0; }
            }
            public long abnormalAntiMask
            {
                [Rva(0xb15640)] get { return 0; }
            }
            public long abnormalComboMask
            {
                [Rva(0xb15700)] get { return 0; }
            }
            public long abnormalComboImmuneMask
            {
                [Rva(0xb156a0)] get { return 0; }
            }
            [Rva(0xb14270)] public bool GetValue(AttributeType attribute, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { finalScaler=finalAddition=multiplier=addition=(FP)0;return false; }
            [Rva(0xb14350)] public override void OnEnter(int lastState) { m_data=data.m_rebornData;m_remainingTime=m_data.rebornTime;m_rebornAfterWave=m_data.rebornAfterWave;m_rebornAfterWaveCnt=m_data.rebornAfterWaveCnt;if(m_rebornAfterWave)m_currentWaveCnt=BattleController.instance.scheduler.spawnedWavesCnt;float speed=_PlayAnimation();data.attributes.AddModifier(this);m_recoverStartHp=m_data.keepAlive?(FP)1/data.maxHp:(FP)0;if(m_data.keepAlive)data.SetHpInternal((FP)1,true,false,false);data.EmitEvent((Entity.Event)0x1c,data);var face=data.faceVector;var dir=new Vector3(face.x,face.y,0f);
                if(!m_data.clearEffectsAfterReborn||m_data.effects==null||m_data.effects.Length==0){BattleController.instance.CreateEffects(m_data.effects,data,data,dir,speed);return;}
                m_effectList=new List<Torappu.Battle.Effects.Effect>();for(int i=0;i<m_data.effects.Length;i++)m_effectList.Add(BattleController.instance.CreateEffect(m_data.effects[i],data,data,dir,speed)); }
            [Rva(0xb14ba0)] public override void OnTick(FP deltaTime) { if(m_rebornAfterWave&&BattleController.instance.scheduler.spawnedWavesCnt<=m_currentWaveCnt+m_rebornAfterWaveCnt)return;_CheckRemainingTime(deltaTime); }
            [Rva(0xb148f0)] public override void OnExit(int newState) { if(m_tween!=null){m_tween.Kill(false);m_tween=null;}data.attributes.RemoveModifier(this);if(m_effectList!=null&&m_effectList.Count!=0)for(int i=m_effectList.Count-1;i>=0;i--){m_effectList[i].FinishMe(false);m_effectList.RemoveAt(i);}data._ReactivateMainTriggerCollider(); }
            [Rva(0xb14180)] public override bool CheckSwitchOut(int nextState) { throw new NoImpl(0xb14180); }
            [Rva(0xb14ea0)] public void _CheckRemainingTime(FP deltaTime) { if(m_remainingTime<deltaTime){m_remainingTime=(FP)0;data.DoReborn(m_data);}else m_remainingTime=m_remainingTime-deltaTime; }
            [Rva(0xb15080)] public float _PlayAnimation() { float speed=1f;if(data.animator.GetAnimationTime("Reborn",out float t)){speed=t/(float)m_data.rebornTime;data.PlayAnimation("Reborn",true,speed,false);}var dur=MathUtil.Clamp01(m_data.hpRechargeRatio)*m_data.rebornTime;
                if(BattleController.isDeterministic)m_tween=BattleController.StartBattleTween(m_recoverStartHp,__PlayAnimation_b__26_0,m_data.hpRatio,dur).SetDelay(m_data.rebornTime-dur).Play();
                else m_tween=DOTweenWrapper.Wrap(BattleUtil.Deprecated_PlayTweenInBattle(DG.Tweening.TweenSettingsExtensions.SetDelay(DG.Tweening.TweenSettingsExtensions.SetTarget(DG.Tweening.DOTween.To(__PlayAnimation_b__26_1,__PlayAnimation_b__26_2,(float)m_data.hpRatio,(float)dur),data),(float)(m_data.rebornTime-dur))));
                return speed; }
            [Rva(0xb15590)] public RebornState() {  }
            [Rva(0xb14c60)] public void __PlayAnimation_b__26_0(FP val) { data.SetHpInternal(data.maxHp*val,true,false,false); }
            [Rva(0xb14d50)] public float __PlayAnimation_b__26_1() { return (float)m_recoverStartHp; }
            [Rva(0xb14da0)] public void __PlayAnimation_b__26_2(float val) { data.SetHpInternal(data.maxHp*(FP)val,true,false,false); }
        }

        public partial class DialogState : BasicState, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
        {
            public FP m_remainingEscapeTime;
            public AnimBundle m_lastPlayedBundle;

            public long attributeMask
            {
                [Rva(0xb076b0)] get { return 0; }
            }
            public long abnormalFlagMask
            {
                [Rva(0xb075f0)] get { return 0x28; }
            }
            public long abnormalImmuneMask
            {
                [Rva(0xb07650)] get { return 0; }
            }
            public long abnormalAntiMask
            {
                [Rva(0xb074d0)] get { return 0; }
            }
            public long abnormalComboMask
            {
                [Rva(0xb07590)] get { return 0; }
            }
            public long abnormalComboImmuneMask
            {
                [Rva(0xb07530)] get { return 0; }
            }
            public bool isHanging
            {
                [Rva(0xb07710)] get { throw new NoImpl(0xb07710); }
                [Rva(0xb07790)] set { throw new NoImpl(0xb07790); }
            }
            [Rva(0xb06790)] public bool GetValue(AttributeType attribute, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { throw new NoImpl(0xb06790); }
            [Rva(0xb06870)] public override void OnEnter(int lastState) { throw new NoImpl(0xb06870); }
            [Rva(0xb06cc0)] public override void OnTick(FP deltaTime) { throw new NoImpl(0xb06cc0); }
            [Rva(0xb06b50)] public override void OnExit(int newState) { throw new NoImpl(0xb06b50); }
            [Rva(0xb06ed0)] public void UpdateMoveAnimation() { throw new NoImpl(0xb06ed0); }
            [Rva(0xb07040)] public void _PlayAnim(object param) { throw new NoImpl(0xb07040); }
            [Rva(0xb073f0)] public DialogState() { throw new NoImpl(0xb073f0); }
        }
    }
}
