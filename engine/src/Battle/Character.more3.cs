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
        public partial class DyingState : BasicState
        {
            [Rva(0xae3560)] public override void OnEnter(int lastState) { throw new NoImpl(0xae3560); }
            [Rva(0xae34f0)] public override bool CheckSwitchOut(int nextState) { throw new NoImpl(0xae34f0); }
            [Rva(0xae3bf0)] public DyingState() { throw new NoImpl(0xae3bf0); }
        }

        public partial class StunState : BasicState
        {
            [Rva(0xaff680)] public override void OnEnter(int lastState) { data.PlayAnimation(data.ContainsAnimation("Stun", true) ? "Stun" : "Die", false, 1f, false); data.EmitEvent(Entity.Event.ON_STUNNED, data.isStunned); }
            [Rva(0xaff920)] public override void OnTick(FP deltaTime) { data.EnsureSkillOnInAbnormalState(); if (!ShouldSwitchToAbnormalState(State.STUN)) SwitchState(State.DEFAULT); }
            [Rva(0xaff840)] public override void OnExit(int newState) { data.EmitEvent(Entity.Event.ON_STUNNED, data.isStunned); }
            [Rva(0xaff5c0)] public override bool CheckSwitchOut(int nextState) { return !data.isStunned || ((uint)nextState <= 13u && ((0x2840u >> nextState) & 1u) != 0) || nextState == 10; }
            [Rva(0xaff9f0)] public StunState() { throw new NoImpl(0xaff9f0); }
        }

        public partial class DisappearState : BasicState
        {
            [Rva(0xae2b80)] public override void OnTick(FP deltaTime) { throw new NoImpl(0xae2b80); }
            [Rva(0xae2c30)] public DisappearState() { throw new NoImpl(0xae2c30); }
        }
    }
}
