using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class FestivalVoiceWeightData : IItemWithWeight
{
    public CharWordShowType showType;
    public float weight;
    public int priority;

    public float weightValue
    {
        [Rva(0x533e30)] get { return weight; }
    }
    [Rva(0x52acc0)] public FestivalVoiceWeightData() { }
}
