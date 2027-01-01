using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// Nested class added in the second skeleton revision

partial class Character
{
    partial class States
    {
        public partial class DozeState : BasicState, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
        {
            public UnitAnimator.CurrentAniState animatorState;

            public long attributeMask
            {
                [Rva(0xae3490)] get { return 0; }
            }
            public long abnormalFlagMask
            {
                [Rva(0xae33d0)] get { return 0x828; }
            }
            public long abnormalImmuneMask
            {
                [Rva(0xae3430)] get { return 0; }
            }
            public long abnormalAntiMask
            {
                [Rva(0xae32b0)] get { return 0; }
            }
            public long abnormalComboMask
            {
                [Rva(0xae3370)] get { return 0; }
            }
            public long abnormalComboImmuneMask
            {
                [Rva(0xae3310)] get { return 0; }
            }
            [Rva(0xae2e80)] public override void OnEnter(int lastState) { data.PlayAnimation(BattleMiscDB.data.miscConfig.defaultDozeAnim, false, BattleMiscDB.data.miscConfig.defaultDozeAnimPlaybackSpeed, false); data.EmitEvent((Entity.Event)0x30, data); data.attributes.AddModifier(this); }
            [Rva(0xae3110)] public override void OnTick(FP deltaTime) { data.EnsureSkillOnInAbnormalState(); if (ShouldSwitchToAbnormalState(State.DOZE)) return; if (!data.isDoze) SwitchState(State.DEFAULT); }
            [Rva(0xae3030)] public override void OnExit(int newState) { data.EmitEvent((Entity.Event)0x30, data); data.attributes.RemoveModifier(this); }
            [Rva(0xae2ce0)] public override bool CheckSwitchOut(int nextState) { return !data.isDoze || nextState is (int)State.DEAD or (int)State.REBORN or (int)State.DYING; }
            [Rva(0xae2da0)] public bool GetValue(AttributeType attributeType, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { throw new NoImpl(0xae2da0); }
            [Rva(0xae3200)] public DozeState() { throw new NoImpl(0xae3200); }
        }

        public partial class FreezeState : BasicState, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
        {
            public UnitAnimator.CurrentAniState animatorState;

            public long attributeMask
            {
                [Rva(0xafc890)] get { return 0; }
            }
            public long abnormalFlagMask
            {
                [Rva(0xafc7d0)] get { return 0x800; }
            }
            public long abnormalImmuneMask
            {
                [Rva(0xafc830)] get { return 0; }
            }
            public long abnormalAntiMask
            {
                [Rva(0xafc6b0)] get { return 0; }
            }
            public long abnormalComboMask
            {
                [Rva(0xafc770)] get { return 0; }
            }
            public long abnormalComboImmuneMask
            {
                [Rva(0xafc710)] get { return 0; }
            }
            [Rva(0xafc160)] public override void OnEnter(int lastState) { animatorState = data.animator.GetCurrentAniState(); data.animator.Stop(); data.EmitEvent(Entity.Event.ON_FROZEN, data.isFrozen); data.attributes.AddModifier(this); }
            [Rva(0xafc510)] public override void OnTick(FP deltaTime) { data.EnsureSkillOnInAbnormalState(); if (!ShouldSwitchToAbnormalState(State.FROZEN) && !data.isFrozen) SwitchState(State.DEFAULT); }
            [Rva(0xafc380)] public override void OnExit(int newState) { data.EmitEvent(Entity.Event.ON_FROZEN, data.isFrozen); data.animator.PlayAnimation(animatorState.animKey, false, animatorState.playSpeed); data.attributes.RemoveModifier(this); }
            [Rva(0xafbfc0)] public override bool CheckSwitchOut(int nextState) { return !data.isFrozen || ((uint)nextState <= 13u && ((0x2460u >> nextState) & 1u) != 0) || nextState == 11; }
            [Rva(0xafc080)] public bool GetValue(AttributeType attributeType, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { addition = multiplier = finalAddition = finalScaler = (FP)0; return false; }
            [Rva(0xafc600)] public FreezeState() { throw new NoImpl(0xafc600); }
        }

        public partial class RebornState : BasicState, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
        {
            public FP m_remainingTime;
            public RebornData m_data;
            public ITweenHandler m_tween;
            public List<Torappu.Battle.Effects.Effect> m_effectList;

            public long attributeMask
            {
                [Rva(0xafdfe0)] get { return 0; }
            }
            public long abnormalFlagMask
            {
                [Rva(0xafdf20)] get { return 0x28; }
            }
            public long abnormalImmuneMask
            {
                [Rva(0xafdf80)] get { return 0; }
            }
            public long abnormalAntiMask
            {
                [Rva(0xafde00)] get { return 0; }
            }
            public long abnormalComboMask
            {
                [Rva(0xafdec0)] get { return 0; }
            }
            public long abnormalComboImmuneMask
            {
                [Rva(0xafde60)] get { return 0; }
            }
            [Rva(0xafcd30)] public bool GetValue(AttributeType attribute, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { throw new NoImpl(0xafcd30); }
            [Rva(0xafce10)] public override void OnEnter(int lastState) { throw new NoImpl(0xafce10); }
            [Rva(0xafd3f0)] public override void OnTick(FP deltaTime) { throw new NoImpl(0xafd3f0); }
            [Rva(0xafd250)] public override void OnExit(int newState) { throw new NoImpl(0xafd250); }
            [Rva(0xafcc40)] public override bool CheckSwitchOut(int nextState) { throw new NoImpl(0xafcc40); }
            [Rva(0xafd7c0)] public float _PlayAnimation() { throw new NoImpl(0xafd7c0); }
            [Rva(0xafdd50)] public RebornState() { throw new NoImpl(0xafdd50); }
            [Rva(0xafd5d0)] public void __PlayAnimation_b__21_0(FP val) { throw new NoImpl(0xafd5d0); }
            [Rva(0xafd6c0)] public void __PlayAnimation_b__21_2(float val) { throw new NoImpl(0xafd6c0); }
        }

        public partial class DialogState : BasicState, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
        {
            public FP m_remainingEscapeTime;
            public AnimBundle m_lastPlayedBundle;

            public long attributeMask
            {
                [Rva(0xae2b20)] get { return 0; }
            }
            public long abnormalFlagMask
            {
                [Rva(0xae2a60)] get { return 0x28; }
            }
            public long abnormalImmuneMask
            {
                [Rva(0xae2ac0)] get { return 0; }
            }
            public long abnormalAntiMask
            {
                [Rva(0xae2940)] get { return 0; }
            }
            public long abnormalComboMask
            {
                [Rva(0xae2a00)] get { return 0; }
            }
            public long abnormalComboImmuneMask
            {
                [Rva(0xae29a0)] get { return 0; }
            }
            [Rva(0xae1e40)] public bool GetValue(AttributeType attribute, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { throw new NoImpl(0xae1e40); }
            [Rva(0xae1f20)] public override void OnEnter(int lastState) { throw new NoImpl(0xae1f20); }
            [Rva(0xae22a0)] public override void OnTick(FP deltaTime) { throw new NoImpl(0xae22a0); }
            [Rva(0xae2130)] public override void OnExit(int newState) { throw new NoImpl(0xae2130); }
            [Rva(0xae24b0)] public void _PlayAnim(object param) { throw new NoImpl(0xae24b0); }
            [Rva(0xae2860)] public DialogState() { throw new NoImpl(0xae2860); }
        }
    }
}
