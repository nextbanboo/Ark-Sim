using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// Nested class added in the second skeleton revision

partial class FaceSwitcher
{
    public partial class HardCoded_InternalSwitchAnimation_BattleTweenVersion : ITweenHandler
    {
        public State m_state;
        public Transform m_transform;
        public FP m_switchTime;
        public Quaternion m_startQuaternion;
        public Quaternion m_phase0Quaternion;
        public Quaternion m_phase1Quaternion;
        public Quaternion m_endQuaternion;
        public System.Action m_onPhaseSwitch;
        public System.Action m_onComplete;
        public BattleTweenMgr.Tween m_curTween;

        [Rva(0x629530)] public HardCoded_InternalSwitchAnimation_BattleTweenVersion(Transform transform, FP switchTime, Vector3 phase0Angles, Vector3 phase1Angles, Vector3 endAngles, System.Action onPhaseSwitch, System.Action onComplete) { throw new NoImpl(0x629530); }
        [Rva(0x628e20)] public bool IsActive() { return m_state != FaceSwitcher.HardCoded_InternalSwitchAnimation_BattleTweenVersion.State.STOPPED; }
        [Rva(0x628ed0)] public HardCoded_InternalSwitchAnimation_BattleTweenVersion Play() { throw new NoImpl(0x628ed0); }
        [Rva(0x628e30)] public void Kill(bool complete)
        {
            var previous = m_state;
            m_state = State.STOPPED;
            if (previous != State.PLAYING) return;
            if (m_curTween != null)
            {
                m_curTween.Kill(false);
                m_curTween = null;
            }
            if (!complete) return;
            m_transform.localRotation = m_endQuaternion;
            m_onComplete?.Invoke();
        }
        [Rva(0x6294d0)] public void _OnComplete() { throw new NoImpl(0x6294d0); }
        [Rva(0x629330)] public void _ConstructTweenChain() { throw new NoImpl(0x629330); }
        [Rva(0x628f10)] public void __ConstructTweenChain_b__16_0(FP val) { throw new NoImpl(0x628f10); }
        [Rva(0x628ff0)] public void __ConstructTweenChain_b__16_1() { throw new NoImpl(0x628ff0); }
        [Rva(0x6291e0)] public void __ConstructTweenChain_b__16_2(FP val) { throw new NoImpl(0x6291e0); }
        [Rva(0x6292c0)] public void __ConstructTweenChain_b__16_3() { throw new NoImpl(0x6292c0); }
        protected HardCoded_InternalSwitchAnimation_BattleTweenVersion() { } // Placeholder: for subclasses and for loading snapshots

        public enum State : byte
        {
            INITED = 0,
            PLAYING = 1,
            STOPPED = 2,
        }
    }
}
