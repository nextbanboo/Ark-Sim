using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class MultiHitUberEffectEmitter : UberEffectEmitter
{
    public bool _useRandomHitEffect;
    public bool _useLoopHitEffect;
    public bool _keepBaseHitEffect;
    public HitEffectGroup[] _hitGroups;
    public CastEffectGroup[] _castGroups;
    public bool _useTimesBasedHitEffect;
    public TimesBasedHitEffectEntry[] _timesBasedHitEffects;
    public bool _oncePerTarget;
    public int m_resolvedTimesIndex;
    public HashSet<uint> m_castedTargetUids;

    [Rva(0x1076b70)] [Visual] public override void Init(AbilityStandard ability) { }
    [Rva(0x10777b0)] [Visual] public override void OnCastStart() { }
    [Rva(0x1076eb0)] [Visual] public override void OnCastFinish(Ability.FinishReason reason) { }
    // Effects are skipped. Picking a random effect consumes one battle random number, so that must still happen
    [Rva(0x1077210)] public override void OnCastOnTarget(Entity target)
    {
        if (!BattleController.instance.gameMode.CheckRenderInvisible(target, (BattleRenderInvisibleMask)2)) return;
        if (_oncePerTarget) { m_castedTargetUids ??= new HashSet<uint>(); if (!m_castedTargetUids.Add(target.instanceUid)) return; }
        if (_keepBaseHitEffect) base.OnCastOnTarget(target);
        if (_useTimesBasedHitEffect && !CollectionExtensions.IsNullOrEmpty(_timesBasedHitEffects))
        {
            int times = ability.blackboard.GetIntOrDefault("times", 1, true);
            for (int i = 0; i < _timesBasedHitEffects.Length; i++) if (_timesBasedHitEffects[i].times == times) { m_resolvedTimesIndex = i; return; }
            m_resolvedTimesIndex = -1;
        }
        if (!CollectionExtensions.IsNullOrEmpty(_hitGroups) && _useRandomHitEffect) BattleController.randomImp.Range(0, _hitGroups.Length);
    }
    [Rva(0x1077b70)] [Visual] public override void OnEvent(AbilityStandard.Event ev) { }
    [Rva(0x1076810)] [Visual] public override void GatherEffects(List<string> effects) { }
    [Rva(0x1077d10)] [Visual] public int _ResolveTimesIndex(int times) { return default; }
    [Rva(0x1077de0)] [Visual] public MultiHitUberEffectEmitter() { }

    public partial struct HitEffectGroup
    {
        public HitEffectOptions[] effects;

        [Rva(0x1086c30)] [Visual] public override string ToString() { return default; }
    }

    public partial struct CastEffectGroup
    {
        public CastEffectOptions[] castEffects;

        [Rva(0x1082510)] [Visual] public override string ToString() { return default; }
    }

    public partial struct TimesBasedHitEffectEntry
    {
        public int times;
        public HitEffectOptions[] effects;

    }
}
