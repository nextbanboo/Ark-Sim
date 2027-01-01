using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharWordData : ICharWordData
{
    public static HashSet<CharWordShowType> ILLUST_SHOW_TYPES;
    public string charWordId;
    public string wordKey;
    public string charId;
    public string voiceId;
    public string voiceText;
    public string voiceTitle;
    public int voiceIndex;
    public CharWordVoiceType voiceType;
    public DataUnlockType unlockType;
    public List<CharWordUnlockParam> unlockParam;
    public string lockDescription;
    public CharWordShowType placeType;
    public string voiceAsset;

    [Rva(0x523c50)] public string GetWordKey() { return wordKey; }
    [Rva(0x523c40)] public string GetCharId() { return charId; }
    [Rva(0x5222c0)] public string GetVoiceId() { return voiceId; }
    [Rva(0xb7e9c0)] public string GetVoiceAsset() { return voiceAsset; }
    [Rva(0x24668d0)] public CharWordData() { throw new NoImpl(0x24668d0); }
    static CharWordData() { } // .cctor 0x24666a0: static data is imported from original memory
}
