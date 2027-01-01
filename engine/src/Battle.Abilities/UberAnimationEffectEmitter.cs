using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class UberAnimationEffectEmitter : UberEffectEmitter
{
    public string _sourceAnimKey;
    public LoopType _loopType;
    public List<AnimationEffectPair> _replaceGroup;
    public AbstractAnimatedAbility m_animatedAbility;
    public int m_currentIndex;

    [Rva(0x10921c0)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard); m_animatedAbility = ability as AbstractAnimatedAbility; m_currentIndex = -1; }
    [Rva(0x10916b0)] [Visual] public override void Init(AbilityStandard ability) { }
    // Effects are skipped. The animation switch is kept, because attack timing follows the animation
    [Rva(0x1091cb0)] public override void OnCastStart()
    {
        base.OnCastStart(); if (m_animatedAbility == null || string.IsNullOrEmpty(_sourceAnimKey)) return;
        if (!string.Equals(_sourceAnimKey, m_animatedAbility.GetAnimKey()) || CollectionExtensions.SafeCount(_replaceGroup) < 1) return;
        _CalculatePlayIndex(); var pair = _replaceGroup[m_currentIndex];
        owner.PlayAnimation(pair.anim, true, (1f / m_animatedAbility.animScale) * m_animatedAbility.spineAnimSpeed, false);
    }
    [Rva(0x1091910)] [Visual] public override void OnCastFinish(Ability.FinishReason reason) { }
    [Rva(0x1091a70)] [Visual] public override void OnCastOnTarget(Entity target) { }
    [Rva(0x1091fc0)] public override void OnEvent(AbilityStandard.Event ev) { base.OnEvent(ev); if (ev == 0) m_currentIndex = -1; }
    [Rva(0x1091450)] [Visual] public override void GatherEffects(List<string> effects) { }
    [Rva(0x1092340)] public void _CalculatePlayIndex()
    {
        int n = CollectionExtensions.SafeCount(_replaceGroup);
        if (_loopType == LoopType.LOOP) { int next = m_currentIndex + 1; m_currentIndex = n <= next ? 0 : next; }
        else if (_loopType == LoopType.RANDOM) m_currentIndex = BattleController.randomImp.Range(0, n);
    }
    [Rva(0x1092540)] [Visual] public UberAnimationEffectEmitter() { }

    public enum LoopType
    {
        LOOP = 0,
        RANDOM = 1,
    }

    public partial struct AnimationEffectPair
    {
        public string anim;
        public CastEffectOptions[] effectOptions;
        public HitEffectOptions[] hitEffectOptions;

    }
}
