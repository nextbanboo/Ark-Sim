using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.CharWord;

public partial struct VoiceQuery
{
    public static VoiceQuery EMPTY;
    public string charId;
    public string tmplId;
    public string voiceId;
    public SkinVoiceType voiceType;
    public VoiceLangType voiceLangType;

    [Rva(0x60ec20)] [Visual] public bool IsEmpty() { return default; }
    [Rva(0x3f6fad0)] [Visual] public string GetWordKey(CharWordShowType showType) { return default; }
    [Rva(0x3f6f5b0)] [Visual] public string GetBaseWordKey(CharWordShowType showType) { return default; }
    [Rva(0x3f6fa60)] [Visual] public string GetRealWordKey(CharWordShowType showType) { return default; }
    [Rva(0x3f6f8b0)] [Visual] public string GetRealWordKeyWithPlayerData(CharWordShowType showType) { return default; }
    [Rva(0x3f6f840)] [Visual] public string GetRealNonPatchKey() { return default; }
    [Rva(0x3f6f680)] [Visual] public string GetRealNonPatchKeyWithPlayerData() { return default; }
    [Rva(0x3f6fc50)] [Visual] public string _GetRealWordKey(string baseKey, VoiceLangType voiceLangType) { return default; }
    [Rva(0x3f6f650)] [Visual] public string GetNonPatchWordKey() { return default; }
    [Rva(0x52d070)] [Visual] public void SetVoiceLangType(VoiceLangType voiceLangType) { }
    [Rva(0x3f6fd30)] [Visual] public static VoiceLangType _TryGetTypeFromPlayerData(string charId, VoiceLangType voiceLangType) { return default; }
    [Rva(0x3f6fb70)] [Visual] public static VoiceQuery SimpleChar(string charId, VoiceLangType voiceLangType) { return default; }
    [Rva(0x3f6f2c0)] [Visual] public static VoiceQuery FromSkinId(string skinId, VoiceLangType voiceLangType) { return default; }
    [Rva(0x3f6f480)] [Visual] public static VoiceQuery FromSkin(CharSkinData skinData, VoiceLangType voiceLangType) { return default; }
    [Rva(0x3f6f210)] [Visual] public bool CheckIfUseVoiceId(CharWordShowType showType) { return default; }
    static VoiceQuery() { } // .cctor 0x527f60: static data is imported from original memory
}
