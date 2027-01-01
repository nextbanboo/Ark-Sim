using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Audio;

public partial class AudioChannelEffect
{
    public int m_sequenceNum;
    public ParamDict m_paramDict;
    public ScaledStopwatch m_phaseTimer;

    public bool isWholeChannels
    {
        [Rva(0x6afa4d0)] [Visual] get { return default; }
    }
    [Rva(0x6af9af0)] [Visual] public void BeginPhase() { }
    [Rva(0x6af9c60)] [Visual] public float GetPhaseElapsedSeconds() { return default; }
    [Rva(0x6afa3e0)] [Visual] public void TickPhase(float timeScale) { }
    [Rva(0x6af9f50)] [Visual] public bool IsEmpty() { return default; }
    [Rva(0x6afa170)] [Visual] public void SetEffectInputParam(EffectInputParam effectInputParam) { }
    [Rva(0x6afa0d0)] [Visual] public void ReverseEffectWithTargetProperty(AudioChannelEffectProperty effectProperty) { }
    [Rva(0x6afa040)] [Visual] public void ReverseAllPropertyEffect() { }
    [Rva(0x6af9cd0)] [Visual] public bool IsChannelMatch(IChannel channel) { return default; }
    [Rva(0x6af9b60)] [Visual] public AudioEffectBaseValueParam GetEffectValueParam(IChannel channel, AudioChannelEffectProperty effectProperty) { return default; }
    [Rva(0x6afa460)] [Visual] public AudioChannelEffect() { }

    public partial interface IChannel
    {
        string GetName();
        BitArray256 GetTags();
    }

    public partial struct AudioEffectBaseValueParam {
    } // Empty shell: not translated

    public partial struct EffectInputParam {
    } // Empty shell: not translated

    public partial class ParamDict {
    } // Empty shell: not translated
}
