using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class VoiceLangInfoData
{
    public string wordkey;
    public VoiceLangType voiceLangType;
    public List<string> cvName;
    public string voicePath;

    [Rva(0x2372b80)] public bool ShouldSerializevoicePath() { throw new NoImpl(0x2372b80); }
    [Rva(0x52acc0)] public VoiceLangInfoData() { }
}
