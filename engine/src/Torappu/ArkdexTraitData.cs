using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkdexTraitData
{
    public int sortId;
    public int traitMask;
    public string traitId;
    public string name;
    public string icon;
    public string description;
    public string color;
    public Blackboard buff;

    [Rva(0x52acc0)] public ArkdexTraitData() { }
}
