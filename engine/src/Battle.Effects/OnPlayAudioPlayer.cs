using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class OnPlayAudioPlayer : Effect.Behaviour, IAudioSource
{
    public string _audioSignal;
    public float _delayToEmit;
    public Vector3 _offset;
    public bool _followOwnerDirection;
    public Coroutine m_coroutine;

    [Rva(0x12bdf90)] [Visual] public override void OnPlay() { }
    [Rva(0x12bdf20)] [Visual] public override void OnFinish() { }
    [Rva(0x12be310)] [Visual] public void _OnPlayInternal() { }
    [Rva(0x12be110)] [Visual] public Vector3 _GetAudioWorldPos() { return default; }
    [Rva(0x12bdeb0)] [Visual] public void GatherAudio(List<string> results) { }
    [Rva(0x12be3c0)] [Visual] public OnPlayAudioPlayer() { }
}
