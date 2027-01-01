using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3SelectStepData
{
    public ActMultiV3PrepareStepType stepType;
    public int sortId;
    public int time;
    public int hintTime;
    public string title;
    public string desc;

    [Rva(0x52acc0)] public ActMultiV3SelectStepData() { }
}
