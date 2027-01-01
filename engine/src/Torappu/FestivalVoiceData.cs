using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class FestivalVoiceData
{
    public CharWordShowType showType;
    public List<FestivalTimeData> timeData;

    [Rva(0x52acc0)] public FestivalVoiceData() { }
}
