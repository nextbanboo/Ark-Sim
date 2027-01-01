using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3WeatherData
{
    public string weatherId;
    public string name;
    public string runeId;
    public string exRuneId;
    public string funcDesc;
    public string desc;
    public bool enableFog;
    public string screenEffectId;

    [Rva(0x52acc0)] public SandboxV3WeatherData() { }
}
