using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ZoneData
{
    public string zoneId;
    public string name;
    public int sortId;
    public bool displayName;
    public string appellation;
    public SandboxV3MapGridPos gridPos;

    [Rva(0x52acc0)] public SandboxV3ZoneData() { }
}
