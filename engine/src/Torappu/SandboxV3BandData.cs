using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BandData
{
    public string bandId;
    public string name;
    public int sortId;
    public string bandIcon;
    public List<SandboxV3BandLevelData> levelList;

    [Rva(0x52acc0)] public SandboxV3BandData() { }
}
