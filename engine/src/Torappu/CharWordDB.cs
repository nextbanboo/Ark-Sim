using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharWordDB : Torappu.DB.ConstTable<CharWordTable, CharWordDB>
{
    public Dictionary<string, ListDict<CharWordShowType, List<CharWordData>>> m_showTypeSeachTable;
    public Dictionary<VoiceLangType, HashSet<string>> m_voiceLangSearchTable;
    public Dictionary<string, string> m_linkagePathTable;

    [Rva(0x2055880)] public override void OnInit() { throw new NoImpl(0x2055880); }
    [Rva(0x2054ce0)] public List<CharWordData> FliterCharWordData(Torappu.CharWord.VoiceQuery query, CharWordShowType showType, List<CharWordData> resultBuffer) { throw new NoImpl(0x2054ce0); }
    [Rva(0x2054d90)] public List<CharWordData> FliterCharWordData(Torappu.CharWord.VoiceQuery query, CharWordShowType showType, DataUnlockType dataUnlockType, List<CharWordData> resultBuffer) { throw new NoImpl(0x2054d90); }
    [Rva(0x2056210)] public void _FilterAllTypesOfCharWordData(Torappu.CharWord.VoiceQuery query, DataUnlockType dataUnlockType, List<CharWordData> result) { throw new NoImpl(0x2056210); }
    [Rva(0x2056090)] public bool _CheckExtraVoiceLangValid(Dictionary<string, ExtraVoiceConfigData> extraVoiceData, Torappu.CharWord.VoiceQuery query, CharWordData charWord) { throw new NoImpl(0x2056090); }
    [Rva(0x2054a30)] public List<CharWordData> FilterCharWordData(CharWordShowType showType, List<CharWordData> resultBuffer) { throw new NoImpl(0x2054a30); }
    [Rva(0x20550b0)] public List<CharWordData> GetCharWordsByWordKey(string wordKey) { throw new NoImpl(0x20550b0); }
    [Rva(0x2055f30)] public Dictionary<string, ListDict<CharWordShowType, List<CharWordData>>> ShowTypeSearchTable() { throw new NoImpl(0x2055f30); }
    [Rva(0x2054bf0)] public CharExtraWordData FindCharExWordData(string wordKey, string voiceId) { throw new NoImpl(0x2054bf0); }
    [Rva(0x20553c0)] public bool GetVoiceLangDataByWordKey(string wordKey, out VoiceLangData voiceLangData) { throw new NoImpl(0x20553c0); }
    [Rva(0x2054940)] public bool CheckWordKeyVoiceLangValid(VoiceLangType voiceLangType, string wordKey) { throw new NoImpl(0x2054940); }
    [Rva(0x20545e0)] public bool CheckCharVoiceLangValid(Torappu.CharWord.VoiceQuery voiceQuery) { throw new NoImpl(0x20545e0); }
    [Rva(0x20544a0)] public bool CheckCharRoleIsNew(string charId) { throw new NoImpl(0x20544a0); }
    [Rva(0x20556a0)] public string GetVoiceLangName(VoiceLangType voiceLangType) { throw new NoImpl(0x20556a0); }
    [Rva(0x20554c0)] public string GetVoiceLangGroupName(VoiceLangGroupType voiceLangGroupType) { throw new NoImpl(0x20554c0); }
    [Rva(0x2055270)] public VoiceLangType GetDefaultVoiceLangType() { throw new NoImpl(0x2055270); }
    [Rva(0x2055f90)] public bool TryGetDefaultVoiceLangType(string charId, out VoiceLangType defaultType) { throw new NoImpl(0x2055f90); }
    [Rva(0x20555c0)] public VoiceLangGroupType GetVoiceLangGroupTypeByType(VoiceLangType voiceLangType) { throw new NoImpl(0x20555c0); }
    [Rva(0x20557a0)] public List<VoiceLangType> GetVoiceLangTypeListByGroupType(VoiceLangGroupType groupType) { throw new NoImpl(0x20557a0); }
    [Rva(0x2054850)] public bool CheckVoiceLangNeedDisplay(VoiceLangType voiceLangType) { throw new NoImpl(0x2054850); }
    [Rva(0x2054760)] public bool CheckVoiceGroupNeedDisplay(VoiceLangGroupType voiceLangGroupType) { throw new NoImpl(0x2054760); }
    [Rva(0x20552f0)] public string GetLinkageVoicePath(string wordKey) { throw new NoImpl(0x20552f0); }
    [Rva(0x20565a0)] public CharWordDB() { throw new NoImpl(0x20565a0); }
}
