using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Audio.Middleware.Data;

public partial class TorappuAudioData
{
    public BGMBank[] bgmBanks;
    public SoundFXBank[] soundFXBanks;
    public SoundFXCtrlBank[] soundFXCtrlBanks;
    public SnapshotBank[] snapshotBanks;
    public BattleVoiceData battleVoice;
    public MusicData[] musics;
    public DuckingData[] duckings;
    public FadeStyleData[] fadeStyles;
    public Dictionary<string, SoundFXVoiceLangData> soundFxVoiceLang;
    public Dictionary<string, string> bankAlias;

    [Rva(0x433b5b0)] [Visual] public TorappuAudioData() { }
}
