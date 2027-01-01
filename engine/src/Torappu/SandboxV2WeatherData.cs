using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2WeatherData
{
    public string weatherId;
    public string name;
    public int weatherLevel;
    public SandboxV2WeatherType weatherType;
    public string weatherTypeName;
    public string weatherIconId;
    public string functionDesc;
    public string description;
    public string buffId;

    [Rva(0x52acc0)] public SandboxV2WeatherData() { }
}
