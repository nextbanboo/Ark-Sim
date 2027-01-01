using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act5FunChoiceRewardData
{
    public string choiceId;
    public string name;
    public float percentage;
    public bool isSpecialStyle;

    [Rva(0x52acc0)] public Act5FunChoiceRewardData() { }
}
