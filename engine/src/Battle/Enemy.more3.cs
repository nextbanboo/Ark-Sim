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
        public partial class AttackState : BasicState
        {
            [Rva(0xafff70)] public override void OnEnter(int lastState) { if(data.isDialogTarget){SwitchState(State.MOVE);return;}if(lastState<1&&!data._SearchAttackTarget()||!data.attackWrapper.Cast(out data.m_attackAbilityCasted,_AttackFinishCallback,true)){SwitchState(State.MOVE);return;}data.OnStartAttack(); }
            [Rva(0xb00290)] public override void OnTick(FP deltaTime) { if(data.isActuallyLevitate){SwitchState(State.LEVITATE);return;}if(data.isStunned){SwitchState(State.STUN);return;}if(data.isFrozen){SwitchState(State.FROZEN);return;}if(data.isPalsying){SwitchState(State.PALSY);return;}if(data.attackAbilityCasted.isCasting)return;SwitchState(State.MOVE); }
            [Rva(0xb00150)] public override void OnExit(int newState) { if(data.attackAbilityCasted!=null)data.attackAbilityCasted.InterruptIfNot();data.OnFinishAttack(); }
            [Rva(0xb00480)] public void _AttackFinishCallback(Ability ability, Ability.FinishReason reason, bool resetCd) { data.OnAfterAttack(ability,false,reason); }
            [Rva(0xb00550)] public AttackState() {  }
        }

        public partial class PalsyState : BasicState
        {
            public const float SHAKE_DEFAULT_TIME = 5f;
            public static Vector3 SHAKE_STRENGTH;
            public Vector3 m_beforePos;
            public DG.Tweening.Tween m_tween;

            [Rva(0xb12b60)] public override void OnEnter(int lastState) { if(!data.isPalsying){SwitchState(State.DEFAULT);return;}data.animator.Stop();_PlayShaking();data.buffContainer.OnTriggerPalsy(); }
            [Rva(0xb12cf0)] public override void OnExit(int newState) { DG.Tweening.TweenExtensions.Kill(m_tween,false);m_tween=null;data.graphicTransform.localPosition=m_beforePos; }
            [Rva(0xb12e10)] public override void OnTick(FP deltaTime) { if(data.isActuallyLevitate){SwitchState(State.LEVITATE);return;}if(data.isStunned){SwitchState(State.STUN);return;}if(data.isFrozen){SwitchState(State.FROZEN);return;}if(!data.isPalsying)SwitchState(State.DEFAULT); }
            [Rva(0xb12a80)] public override bool CheckSwitchOut(int nextState) { return !data.isPalsying||(uint)nextState<=0xe&&(0x6330>>nextState&1)!=0||nextState==0xa; }
            [Rva(0xb12fb0)] public void _PlayShaking() { m_beforePos=data.graphicTransform.localPosition;m_tween=DG.Tweening.TweenSettingsExtensions.SetLoops(DG.Tweening.TweenSettingsExtensions.SetTarget(DG.Tweening.ShortcutExtensions.DOShakePosition(data.graphicTransform,5f,SHAKE_STRENGTH,10,90f,false,true,DG.Tweening.ShakeRandomnessMode.Full),data),-1); }
            [Rva(0xb13220)] public PalsyState() {  }
            static PalsyState() { } // .cctor 0xb131d0: static data is imported from original memory
        }

        public partial class FallDownState : BasicState
        {
            public float FALLDOWN_TIME;
            public float FALLDOWN_HEIGHT_OFFSET;
            public float FALLDOWN_SHRINK_SCALE;
            public DG.Tweening.Tween m_tween;

            [Rva(0xb0b3a0)] public override void OnEnter(int lastState) { throw new NoImpl(0xb0b3a0); }
            [Rva(0xb0b4e0)] public override void OnExit(int newState) { throw new NoImpl(0xb0b4e0); }
            [Rva(0xb0b330)] public override bool CheckSwitchOut(int nextState) { return false; }
            [Rva(0xb0b5c0)] public void _PlayAnimation() { throw new NoImpl(0xb0b5c0); }
            [Rva(0xb0bce0)] public FallDownState() { throw new NoImpl(0xb0bce0); }
        }
    }
}
