using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class UberEffectEmitter : AbstractEffectEmitter
{
    public HitEffectOptions[] _hitEffects;
    public CastEffectOptions[] _castEffects;
    public AttachEffectOptions[] _attachEffects;
    public InputTargetEffectOptions[] _inputTargetEffects;
    public CastTargetEffectOptions[] _castTargetEffects;
    public bool _convertCastEndToAttachFinish;
    public bool _recalculatePlaybackSpeed;
    public float _preDelayFactor;
    public List<EffectOptions> m_allEffects;

    public bool recalculatePlaybackSpeed
    {
        [Rva(0x1093470)] [Visual] get { return default; }
    }
    public override float playbackSpeed
    {
        [Rva(0x10932c0)] [Visual] get { return default; }
    }
    [Rva(0x1092ac0)] [Visual] public override void Init(AbilityStandard ability) { base.Init(ability); }
    [Rva(0x1092f30)] [Visual] public override void OnCastStart() { }
    [Rva(0x1092d10)] [Visual] public override void OnCastFinish(Ability.FinishReason reason) { }
    [Rva(0x1092e20)] [Visual] public override void OnCastOnTarget(Entity target) { }
    [Rva(0x1093030)] [Visual] public override void OnEvent(AbilityStandard.Event ev) { }
    [Rva(0x10929b0)] [Visual] public override void GatherEffects(List<string> effects) { }
    [Visual] public void _GatherEffects<T>(List<string> effects, T[] options) where T : EffectOptions { }
    [Rva(0x1093190)] [Visual] public UberEffectEmitter() { }

    public partial class EffectOptions
    {
        public DirectionType _directionType;
        public string[] _effects;
        public UberEffectEmitter m_holder;
        public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_allEffects;

        public string effect
        {
            [Rva(0x1085090)] [Visual] get { return default; }
            [Rva(0x1085190)] [Visual] set { }
        }
        public string[] effects
        {
            [Rva(0x523c50)] [Visual] get { return default; }
            [Rva(0x52e730)] [Visual] set { }
        }
        public bool isSingle
        {
            [Rva(0xd7cb20)] [Visual] get { return default; }
        }
        public float playbackSpeed
        {
            [Rva(0x1085140)] [Visual] get { return default; }
        }
        public Entity owner
        {
            [Rva(0x1085120)] [Visual] get { return default; }
        }
        public KeyValuePair<Vector2, ObjectPtr<Entity>> inputTarget
        {
            [Rva(0x10850c0)] [Visual] get { return default; }
        }
        public bool isFirstAttack
        {
            [Rva(0x1085100)] [Visual] get { return default; }
        }
        public List<ObjectPtr<Entity>> castTargets
        {
            [Rva(0x1085070)] [Visual] get { return default; }
        }
        public List<ObjectPtr<Torappu.Battle.Effects.Effect>> allEffects
        {
            [Rva(0x1084fe0)] [Visual] get { return default; }
        }
        [Rva(0x525050)] [Visual] public virtual void Init(UberEffectEmitter holder) { }
        [Rva(0x527f60)] [Visual] public virtual void OnCastOnTarget(Entity target) { }
        [Rva(0x1084820)] [Visual] public virtual void OnCastStart() { }
        [Rva(0x1084810)] [Visual] public virtual void OnCastFinish(Ability.FinishReason reason) { }
        [Rva(0x527f60)] [Visual] public virtual void OnEvent(AbilityStandard.Event ev) { }
        [Rva(0x1084d50)] [Visual] public void _ClearAllEffects() { }
        [Rva(0x1084920)] [Visual] public bool TryGetEffect(out string effect) { effect = default; return default; }
        [Rva(0x1084740)] [Visual] public Entity GetInputTargetAsEntity() { return default; }
        [Rva(0x10834b0)] [Visual] public virtual void GatherEffects(List<string> effects) { }
        [Rva(0x1084600)] [Visual] public void GatherDirectionalEffects(List<string> effects) { }
        [Rva(0x1084890)] [Visual] public override string ToString() { return default; }
        [Rva(0x1080f20)] [Visual] public EffectOptions() { }

        public enum DirectionType
        {
            NONE = 0,
            L_OR_R = 1,
            U_OR_D = 2,
            FOUR_DIR = 3,
            UD_OR_LR = 4,
            FOUR_DIR_FIXED = 5,
        }
    }

    public partial class HitEffectOptions : EffectOptions
    {
        public bool _oneshot;
        public AbilityStandard.Event _endEvent;
        public bool _onlyOnce;
        public bool _useFourDirectionalFace;
        public bool _useOwnerToTargetDirection;
        public bool _playIfNotInputTarget;
        public bool _playOnlyIfInputTarget;
        public bool m_casted;
        public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_effects;

        public bool oneshot
        {
            [Rva(0x876920)] [Visual] get { return default; }
        }
        [Rva(0x1086ce0)] [Visual] public override void Init(UberEffectEmitter holder) { }
        [Rva(0x1087340)] [Visual] public override void OnCastStart() { }
        [Rva(0x1086d80)] [Visual] public override void OnCastFinish(Ability.FinishReason reason) { }
        [Rva(0x1086dc0)] [Visual] public override void OnCastOnTarget(Entity target) { }
        [Rva(0x1087400)] [Visual] public override void OnEvent(AbilityStandard.Event ev) { }
        [Rva(0x1087420)] [Visual] public override string ToString() { return default; }
        [Rva(0x10874d0)] [Visual] public void _ClearEffects() { }
        [Rva(0x1087630)] [Visual] public HitEffectOptions() { }
    }

    public partial class CastEffectOptions : EffectOptions
    {
        public bool _oneshot;
        public AbilityStandard.Event _startEvent;
        public AbilityStandard.Event _endEvent;
        public bool _onlyOnce;
        public bool _useFourDirectionalFace;
        public float _delayIfFirstAttack;
        public string _hookEffectAfterFirstAttack;
        public bool m_casted;
        public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_effects;

        public bool oneshot
        {
            [Rva(0x876920)] [Visual] get { return default; }
        }
        [Rva(0x10827f0)] [Visual] public override void Init(UberEffectEmitter holder) { }
        [Rva(0x10828d0)] [Visual] public override void OnCastStart() { }
        [Rva(0x1082890)] [Visual] public override void OnCastFinish(Ability.FinishReason reason) { }
        [Rva(0x1082990)] [Visual] public override void OnEvent(AbilityStandard.Event ev) { }
        [Rva(0x1082d20)] [Visual] public override string ToString() { return default; }
        [Rva(0x10825c0)] [Visual] public virtual Torappu.Battle.Effects.Effect CreateEffect(string effect) { return default; }
        [Rva(0x1082b20)] [Visual] public virtual void PlayEffect() { }
        [Rva(0x1082770)] [Visual] public override void GatherEffects(List<string> effects) { }
        [Rva(0x1083030)] [Visual] public void _ClearEffects() { }
        [Rva(0x1083190)] [Visual] public CastEffectOptions() { }
    }

    public partial class AttachEffectOptions : EffectOptions
    {
        public bool _onlyAttachOnDummy;
        public ObjectPtr<Torappu.Battle.Effects.Effect> m_effect;

        [Rva(0x1080c10)] [Visual] public override void OnEvent(AbilityStandard.Event ev) { }
        [Rva(0x1080e70)] [Visual] public void _ClearEffect() { }
        [Rva(0x1080f20)] [Visual] public AttachEffectOptions() { }
    }

    public partial class InputTargetEffectOptions : CastEffectOptions
    {
        public bool _useInputPos;

        [Rva(0x1087690)] [Visual] public override Torappu.Battle.Effects.Effect CreateEffect(string effect) { return default; }
        [Rva(0x1083190)] [Visual] public InputTargetEffectOptions() { }
    }

    public partial class CastTargetEffectOptions : CastEffectOptions
    {
        [Rva(0x10834b0)] [Visual] public override void GatherEffects(List<string> effects) { }
        [Rva(0x10834c0)] [Visual] public override void PlayEffect() { }
        [Rva(0x1083190)] [Visual] public CastTargetEffectOptions() { }
    }
}
