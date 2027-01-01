using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AnimationEmitBehaviour : AbilityStandard.Behaviour
{
    public AnimationSetting[] _settings;
    public BuffAnimationHookSetting[] _hookSettings;
    public bool _hookAbilityAnim;
    public AbstractAnimatedAbility m_animatedAbility;

    [Rva(0x104c2b0)] public override void OnEvent(AbilityStandard.Event ev) { base.OnEvent(ev);if(owner.isValid && owner.alive){foreach(var s in _settings)if(s.ev==ev)_DoPlayAnimation(s);} }
    [Rva(0x104c470)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);m_animatedAbility=ability as AbstractAnimatedAbility; }
    [Rva(0x104c0a0)] public override void OnCastStart() {
        base.OnCastStart();
        if (!_hookAbilityAnim || m_animatedAbility == null || _hookSettings.Length == 0) return;
        var key = m_animatedAbility.GetAnimKey();
        foreach (var setting in _hookSettings)
        {
            if (!owner.ContainsBuff(setting.buffKey) || !string.Equals(setting.fromAnimKey, key) || string.IsNullOrEmpty(setting.toAnimKey)) continue;
            owner.PlayAnimation(setting.toAnimKey, true, (1f / m_animatedAbility.animScale) * m_animatedAbility.spineAnimSpeed, false);
            return;
        }
    }
    [Rva(0x104c5e0)] public void _DealWithDirection(AnimationSetting setting) { throw new NoImpl(0x104c5e0); }
    [Rva(0x104c750)] public void _DoPlayAnimation(AnimationSetting setting) { if(setting.checkCanUseAbilityFlag && !owner.canUseAbility)return;if(setting.checkCannotUseWhenNotIdle && (int)owner.currentStateId!=1)return;if(setting.faceToIdleDirection){if(owner is Character c)c.TryFaceToIdleDirection();else owner.FaceToDirection(false,true);}var key=setting.anim;foreach(var h in _hookSettings){if(string.Equals(h.fromAnimKey,key)&&owner.ContainsBuff(h.buffKey)){key=h.toAnimKey;break;}}owner.PlayAnimation(key,setting.forceFromStart,1f,false); }
    [Rva(0x104cac0)] public string _HookAnimationIfNot(string fromAnimKey) { throw new NoImpl(0x104cac0); }
    [Rva(0x104cbe0)] public AnimationEmitBehaviour() { throw new NoImpl(0x104cbe0); }

    public partial class AnimationSetting
    {
        public AbilityStandard.Event ev;
        public string anim;
        public bool forceFromStart;
        public bool faceToIdleDirection;
        public bool checkCanUseAbilityFlag;
        public bool checkCannotUseWhenNotIdle;

        [Rva(0x52acc0)] public AnimationSetting() { }
    }

    public partial class BuffAnimationHookSetting
    {
        public string buffKey;
        public string fromAnimKey;
        public string toAnimKey;

        [Rva(0x52acc0)] public BuffAnimationHookSetting() { }
    }
}
