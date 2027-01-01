using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Skills;

public partial class ChantBeforeSkill : BasicSkill.Behaviour, IEffectSource, IBuffSource
{
    public AnimationBundle _animation;
    public bool _suspendableWhenMainChant;
    public bool _suspendableWhenExtraChant;
    public bool _finishBuffWhenSkillEnd;
    public BuffData[] _buffsWhenStartChant;
    public BuffData[] _buffsWhenMainChantEnd;
    public BuffData[] _buffsWhenExtraChantEnd;
    public string[] _mainChantEffects;
    public string[] _extraChantEffects;
    public string[] _chantSuccessEffects;
    public string[] _beforeEndEffects;
    public bool m_started;
    public float m_duration;
    public float m_extraDuration;
    public float m_totalDuration;
    public PeriodicTimer m_durationTimer;
    public PeriodicTimer m_extraDurationTimer;
    public List<uint> m_buffUids;
    public List<Torappu.Battle.Effects.Effect> m_mainChantEffectList;
    public List<Torappu.Battle.Effects.Effect> m_extraChantEffectList;
    public Torappu.Audio.Middleware.AudioAtom[] m_atoms;
    public bool m_isReplaceAnimation;
    public AnimationBundle m_replaceAnimation;

    public float chantProgress
    {
        [Rva(0xd8e5c0)] get { throw new NoImpl(0xd8e5c0); }
    }
    public virtual bool isInChant
    {
        [Rva(0xd8e790)] get { throw new NoImpl(0xd8e790); }
    }
    public bool isInExtraChant
    {
        [Rva(0xd8e820)] get { throw new NoImpl(0xd8e820); }
    }
    public bool chantAvailable
    {
        [Rva(0xd8e550)] get { throw new NoImpl(0xd8e550); }
    }
    public bool suspendable
    {
        [Rva(0xd8e890)] get { throw new NoImpl(0xd8e890); }
    }
    [Rva(0xd8c220)] public virtual void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xd8c220); }
    [Rva(0xd8c330)] public void GatherEffects(List<string> effects) { throw new NoImpl(0xd8c330); }
    [Rva(0xd8c090)] public override void AssignData(Blackboard blackboard) { throw new NoImpl(0xd8c090); }
    [Rva(0xd8c480)] public AnimationBundle GetAnimationBundle() { throw new NoImpl(0xd8c480); }
    [Rva(0xd8c910)] public void ReplaceAnimationBundle(string beginAnim, string loopAnim, string endAnim) { throw new NoImpl(0xd8c910); }
    [Rva(0xd8c180)] public void ClearReplaceAnimationBundle() { throw new NoImpl(0xd8c180); }
    [Rva(0xd8c6b0)] public override void OnTick(FP deltaTime) { throw new NoImpl(0xd8c6b0); }
    [Rva(0xd8c5c0)] public override void OnCastSucceed() { throw new NoImpl(0xd8c5c0); }
    [Rva(0xd8c630)] public override void OnSkillEnd() { throw new NoImpl(0xd8c630); }
    [Rva(0xd8ca40)] public virtual IEnumerator StartChant() { throw new NoImpl(0xd8ca40); }
    [Rva(0xd8cda0)] public virtual void _OnAfterChantStart() { }
    [Rva(0xd8ce00)] public virtual void _OnBeforeChantFinish() { }
    [Rva(0xd8e0a0)] public virtual IEnumerator _WaitChantSeconds(float seconds, string anim, bool forceFromStart, float animSpeed, ChantAnimStage animStage) { throw new NoImpl(0xd8e0a0); }
    [Rva(0xd8e270)] public virtual IEnumerator _WaitChantSeconds(float seconds) { throw new NoImpl(0xd8e270); }
    [Rva(0xd8d1d0)] public void _OnChantStart() { throw new NoImpl(0xd8d1d0); }
    [Rva(0xd8ce60)] public void _OnChantEnd() { throw new NoImpl(0xd8ce60); }
    [Rva(0xd8d570)] public void _OnMainChantSucceed() { throw new NoImpl(0xd8d570); }
    [Rva(0xd8d420)] public void _OnExtraChantSucceed() { throw new NoImpl(0xd8d420); }
    [Rva(0xd8c540)] public virtual void InterruptChantIfNot() { throw new NoImpl(0xd8c540); }
    [Rva(0xd8e010)] public void _ResetChant() { throw new NoImpl(0xd8e010); }
    [Rva(0xd8cb10)] public void _ClearBuffs() { throw new NoImpl(0xd8cb10); }
    [Rva(0xd8dda0)] public void _PlayMainChantEffects() { throw new NoImpl(0xd8dda0); }
    [Rva(0xd8db30)] public void _PlayExtraChantEffects() { throw new NoImpl(0xd8db30); }
    [Rva(0xd8d6b0)] public void _PlayBeforeEndEffects() { throw new NoImpl(0xd8d6b0); }
    [Rva(0xd8d8f0)] public void _PlayChantSuccessEffects() { throw new NoImpl(0xd8d8f0); }
    [Rva(0xd8cc00)] public void _ClearChantDuringEffects() { throw new NoImpl(0xd8cc00); }
    [Rva(0xd8e320)] public ChantBeforeSkill() { throw new NoImpl(0xd8e320); }

    public partial struct AnimationBundle
    {
        public string beginAnim;
        public string loopAnim;
        public string endAnim;

    }

    public enum ChantAnimStage
    {
        BEGIN = 0,
        LOOP = 1,
        END = 2,
    }
}
