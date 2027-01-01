using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ExtraVoiceConfigData
{
    public string voiceId;
    public List<VoiceLangType> validVoiceLang;

    [Rva(0x52acc0)] public ExtraVoiceConfigData() { }
}
