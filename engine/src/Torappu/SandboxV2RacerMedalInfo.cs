using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RacerMedalInfo
{
    public string medalId;
    public int sortId;
    public string name;
    public string desc;
    public string iconId;
    public string smallIconId;

    [Rva(0x52acc0)] public SandboxV2RacerMedalInfo() { }
}
