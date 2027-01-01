using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandbookTeamData
{
    public string powerId;
    public int orderNum;
    public int powerLevel;
    public string powerName;
    public string powerCode;
    public string color;
    public bool isLimited;
    public bool isRaw;

    [Rva(0x52acc0)] public HandbookTeamData() { }
}
