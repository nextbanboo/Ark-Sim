using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class SwitchableBackEffect : Effect.Behaviour, IEffectSource, IHookEffectBehaviour
{
    public string _backEffect;
    public bool _forceCheckInUpdate;
    public bool _oneShot;
    public bool _useBehaviourPause;
    public bool _syncPlayBackSpeed;
    public bool _createEffectOnStart;
    public bool _predictFaceDirection;
    public bool _predictOnlyWhenDirectionNonBack;
    public bool _preserveBackWhenPredictingDirection;
    public ObjectPtr<Effect> m_backEffect;
    public bool m_cachedIsBack;

    [Rva(0x12cd160)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12cd260)] [Visual] public void _CreateEffectOnStart() { }
    [Rva(0x12ccfd0)] [Visual] public void GatherEffects(List<string> effects) { }
    [Rva(0x12cd070)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12cd1e0)] [Visual] public void Update() { }
    [Rva(0x12cd590)] [Visual] public void _UpdateFace(bool force) { }
    [Rva(0x12cd4a0)] [Visual] public bool _ResolveIsBack(SharedConsts.Direction ownerDirection, bool ownerFaceToBack, Vector2 faceTo) { return default; }
    [Rva(0x12ccf70)] [Visual] public void ChangeEffectsExt(string ext) { }
    [Rva(0x12cd9c0)] [Visual] public SwitchableBackEffect() { }
}
