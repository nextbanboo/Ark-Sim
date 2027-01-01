using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2ZoneData
{
    public string zoneId;
    public string zoneName;
    public bool displayName;
    public string appellation;

    [Rva(0x52acc0)] public SandboxV2ZoneData() { }
}
