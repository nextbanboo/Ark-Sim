using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Audio.Middleware.Data;

public partial class TorappuAudioDB : Torappu.DB.ConstTable<TorappuAudioData, TorappuAudioDB>
{
    public Dictionary<string, MusicData> m_srcBankToMusic;
    public Dictionary<string, MusicData> m_musicSearchTable;
    public Dictionary<string, BGMBank> m_bgmBankTable;
    public Dictionary<string, DuckingData> m_duckingDataTable;
    public Dictionary<string, FadeStyleData> m_fadeStyleTable;

    [Rva(0x433ad90)] [Visual] public override void OnInit() { }
    [Rva(0x433abd0)] [Visual] public MusicData GetMusicByBankName(string bankName) { return default; }
    [Rva(0x433ace0)] [Visual] public MusicData GetMusicById(string musicId) { return default; }
    [Rva(0x433a930)] [Visual] public BGMBank GetBgmBankByName(string bgmBankName) { return default; }
    [Rva(0x433aa10)] [Visual] public DuckingData GetDuckingDataByBankName(string bankName) { return default; }
    [Rva(0x433aaf0)] [Visual] public FadeStyleData GetFadeStyleDataByName(string styleName) { return default; }
    [Rva(0x433a5b0)] [Visual] public void GetBanks(Dictionary<string, List<Bank>> banks) { }
    [Rva(0x433b260)] [Visual] public void _TryAddBank(Dictionary<string, List<Bank>> dict, Bank bank) { }
    [Rva(0x433b3c0)] [Visual] public TorappuAudioDB() { }
}
