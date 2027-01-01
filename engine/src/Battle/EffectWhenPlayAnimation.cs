using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class EffectWhenPlayAnimation : UnitAnimator.Behaviour, IEffectSource
{
    public List<AnimationEffectOption> _animationEffectOptions;
    public string m_lastAnimationName;
    public ListDict<string, List<ObjectPtr<Torappu.Battle.Effects.Effect>>> m_allEffects;

    [Rva(0x624a90)] public override void OnFinish()
    {
        if (m_allEffects != null && m_allEffects.Count > 0)
        {
            foreach (var (_, list) in m_allEffects)
                foreach (var ptr in list)
                    if (ptr.isValid)
                        ptr.Lock().FinishMe(true);
            m_allEffects.Clear();
        }
        base.OnFinish();
    }
    [Rva(0x624980)] public override void OnEvent(Event ev, ValueBundle arg)
    {
        if (ev == Event.ON_ANIMATION_STOP)
        {
            _OnPlayAnimation(m_lastAnimationName, false);
            m_lastAnimationName = null;
        }
        else if (ev == Event.ON_PLAY_ANIMATION)
        {
            _OnPlayAnimation(m_lastAnimationName, false);
            m_lastAnimationName = arg.strVal;
            _OnPlayAnimation(m_lastAnimationName, true);
        }
    }
    [Rva(0x624e00)] public void _OnPlayAnimation(string animationName, bool isPlay)
    {
        if (animationName == null)
            return;
        if (isPlay)
        {
            foreach (var option in _animationEffectOptions)
                if (option.animationName == animationName)
                    _PlayEffect(option);
            return;
        }
        m_allEffects ??= new ListDict<string, List<ObjectPtr<Torappu.Battle.Effects.Effect>>>();
        if (!m_allEffects.TryGetValue(animationName, out var list))
            return;
        foreach (var ptr in list)
            if (ptr.isValid)
                ptr.Lock().FinishMe(true);
        list.Clear();
    }
    [Rva(0x6251d0)] public void _PlayEffect(AnimationEffectOption option)
    {
        if (option.effects == null || option.effects.Count == 0)
            return;
        foreach (var key in option.effects)
        {
            var face = animator.host.faceVector;
            var fx = BattleController.instance.CreateEffect(key, animator.host, animator.host, face, 1f);
            if (fx == null || option.oneShot)
                continue;
            m_allEffects ??= new ListDict<string, List<ObjectPtr<Torappu.Battle.Effects.Effect>>>();
            if (!m_allEffects.TryGetValue(option.animationName, out var list))
                m_allEffects[option.animationName] = list = new List<ObjectPtr<Torappu.Battle.Effects.Effect>>();
            list.Add(fx);
        }
    }
    [Rva(0x6247b0)] public void GatherEffects(List<string> effects) { if (_animationEffectOptions != null) foreach (var o in _animationEffectOptions) if (o.effects != null && o.effects.Count > 0) effects.AddRange(o.effects); }
    [Rva(0x625640)] public EffectWhenPlayAnimation() { }

    public partial class AnimationEffectOption : IEffectSource
    {
        public string animationName;
        public List<string> effects;
        public bool oneShot;

        [Rva(0x61dfc0)] public void GatherEffects(List<string> effects) { if (this.effects != null && this.effects.Count > 0) effects.AddRange(this.effects); }
        [Rva(0x52acc0)] public AnimationEffectOption() { }
    }
}
