using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class FestivalTimeData
{
    public FestivalVoiceTimeType timeType;
    public FestivalTimeInterval interval;

    [Rva(0x52acc0)] public FestivalTimeData() { }
}
