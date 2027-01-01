using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AutoChessSkinVoiceTriggerData
{
    public CharWordShowType trigger;
    public float probability;
    public int cd;
    public int priority;

    [Rva(0x52acc0)] public AutoChessSkinVoiceTriggerData() { }
}
