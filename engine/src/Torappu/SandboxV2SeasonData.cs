using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2SeasonData
{
    public SandboxV2SeasonType seasonType;
    public string name;
    public string functionDesc;
    public string description;
    public string color;

    [Rva(0x52acc0)] public SandboxV2SeasonData() { }
}
