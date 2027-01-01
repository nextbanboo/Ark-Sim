using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharExtraWordData : ICharWordData
{
    public const string CHAR_WORD_ID_FORMAT = "{0}_{1}";
    public const string VOICE_ASSET_FORMAT = "{0}/{1}";
    public string wordKey;
    public string charId;
    public string voiceId;
    public string voiceText;

    public string charWordId
    {
        [Rva(0x2466330)] get { throw new NoImpl(0x2466330); }
    }
    [Rva(0x52e660)] public string GetWordKey() { return wordKey; }
    [Rva(0x523c50)] public string GetCharId() { return charId; }
    [Rva(0x523c40)] public string GetVoiceId() { return voiceId; }
    [Rva(0x24662e0)] public string GetVoiceAsset() { throw new NoImpl(0x24662e0); }
    [Rva(0x2466290)] public static string GenerateCharWordId(string wordKey, string voiceId) { throw new NoImpl(0x2466290); }
    [Rva(0x52acc0)] public CharExtraWordData() { }
}
