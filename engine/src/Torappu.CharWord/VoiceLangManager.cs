using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.CharWord;

public partial class VoiceLangManager : Singleton<VoiceLangManager>
{
    public static VoiceLangType[] I18N_PREF_ORDER_FLEX;
    public static VoiceLangType[] I18N_PREF_ORDER_FIXED;
    public HotUpdatePref m_hotupdatePrefCache;

    [Visual] public static IEnumerator<PrefType> EnumerateTypeWithI18NPrefOrder<PrefType>(Func<VoiceLangType, PrefType> convertFunc) { return default; }
    [Rva(0x3f548b0)] [Visual] public VoiceLangManager() { }
    [Rva(0x3f52500)] [Visual] public bool GetCharVoiceLangType(string charId, out VoiceLangType voiceLangType) { voiceLangType = default; return default; }
    [Rva(0x3f52cb0)] [Visual] public VoicePath GetVoicePathWithPlayerChar(ICharWordData charWordData) { return default; }
    [Rva(0x3f53ec0)] [Visual] public bool TryHookAudioByFxLang(VoiceQuery voiceQuery, string eventName, Dictionary<string, Torappu.Audio.Middleware.Data.SoundFXVoiceLangData> soundFxVoiceLang, out string replacedSignal) { replacedSignal = default; return default; }
    [Rva(0x3f523c0)] [Visual] public bool GetCharLangTypeOrDefault(VoiceQuery voiceQuery, out VoiceLangType voiceLangType) { voiceLangType = default; return default; }
    [Rva(0x3f52a30)] [Visual] public VoicePath GetVoicePathByType(ICharWordData charWordData, VoiceLangType preferLangType, bool needDefault) { return default; }
    [Rva(0x3f521d0)] [Visual] public bool GetCharDefaultVoiceLangType(string charId, string wordKey, out VoiceLangType defaultVoiceLang) { defaultVoiceLang = default; return default; }
    [Rva(0x3f51e50)] [Visual] public bool CheckVoiceLangTypeValid(ICharWordData charWordData, VoiceLangType voiceLangType) { return default; }
    [Rva(0x3f51c40)] [Visual] public bool CheckVoiceLangGroupResValid(VoiceLangGroupType groupType) { return default; }
    [Rva(0x3f51cf0)] [Visual] public bool CheckVoiceLangTypeResValid(VoiceLangType voiceLangType) { return default; }
    [Rva(0x3f51f70)] [Visual] public bool CheckWordKeyDisplay(string wordKey) { return default; }
    [Rva(0x3f53180)] [Visual] public void LoadResValidPrevNearestTimeData(long timestamp, out NewVoiceTimeData newVoiceTimeData, out Dictionary<VoiceLangType, NewVoiceTimeData> newTypedVoiceTimeDataDict) { newVoiceTimeData = default; newTypedVoiceTimeDataDict = default; }
    [Rva(0x3f526f0)] [Visual] public VoiceLangType GetGlobalVoiceLang() { return default; }
    [Rva(0x3f541c0)] [Visual] public void UpdateGlobalVoiceLangWithPlayerData() { }
    [Rva(0x3f53d00)] [Visual] public void SetHotUpdatePref(HotUpdatePref pref) { }
    [Rva(0x3f527d0)] [Visual] public VoiceLangType GetVoiceLangTypeFromHotUpdatePref() { return default; }
    [Rva(0x3f542c0)] [Visual] public static VoiceLangType _GetGlobalLangTypeFromPlayerPref() { return default; }
    [Rva(0x3f54710)] [Visual] public static VoiceLangType _PrefToLangType(HotUpdatePref pref) { return default; }
    [Rva(0x3f52eb0)] [Visual] public static string HotUpdatePrefToResType(HotUpdatePref pref) { return default; }
    [Rva(0x3f53d90)] [Visual] public bool ShouldSelectGlobalPref() { return default; }
    [Rva(0x3f52fc0)] [Visual] public bool IsCharNeedNewVoiceTrackPoint(string charId) { return default; }
    [Rva(0x3f53620)] [Visual] public void SaveCharNewVoiceVisited(string charId) { }
    [Rva(0x3f53810)] [Visual] public void SaveCharsNewVoiceVisited(IEnumerator<string> charIdIter) { }
    [Rva(0x3f53090)] [Visual] public bool IsCharWithTypeNeedNewTrackPoint(string charId, VoiceLangType voiceLangType) { return default; }
    [Rva(0x3f536f0)] [Visual] public void SaveCharWithTypeNewVisited(string charId, VoiceLangType voiceLangType) { }
    [Rva(0x3f53a40)] [Visual] public void SaveCharsWithTypeNewVisited(IEnumerator<string> charIdIter) { }
    [Rva(0x3f54450)] [Visual] public static VoicePath _GetVoicePath(VoiceLangType langType, string wordKey, string voiceAsset) { return default; }
    [Rva(0x3f54340)] [Visual] public NewVoiceTimeData _GetPrevNearestTimeDataInList(List<NewVoiceTimeData> timeSortedList, long timestamp) { return default; }
    [Rva(0x3f52860)] [Visual] public static string GetVoicePathByGroupType(VoiceLangGroupType groupType, string wordKey, string voiceAsset) { return default; }
    [Rva(0x3f52e00)] [Visual] public static string GetVoiceSettingTrackType(VoiceLangType voiceType) { return default; }
    static VoiceLangManager() { } // .cctor 0x3f547c0: static data is imported from original memory

    public enum HotUpdatePref {
    } // Empty shell: not translated

    public partial struct VoicePath {
    } // Empty shell: not translated
}
