using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class VoiceLangData
{
    public List<string> wordkeys;
    public string charId;
    public Dictionary<VoiceLangType, VoiceLangInfoData> voiceLangInfoDataDict;

    [Rva(0x26a6090)] public VoiceLangData() { throw new NoImpl(0x26a6090); }
}
