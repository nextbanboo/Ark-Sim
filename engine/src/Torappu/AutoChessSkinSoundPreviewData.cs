using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AutoChessSkinSoundPreviewData
{
    public string soundId;
    public int sortId;
    public string title;
    public string voiceUse;
    public string voiceId;
    public CharWordShowType placeType;
    public string sfxModule;
    public string sfxPlaySignal;
    public string sfxSubSignal;

    [Rva(0x52acc0)] public AutoChessSkinSoundPreviewData() { }
}
