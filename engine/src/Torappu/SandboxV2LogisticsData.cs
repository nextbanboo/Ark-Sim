using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2LogisticsData
{
    public string id;
    public string desc;
    public string noBuffDesc;
    public string iconId;
    public ProfessionCategory profession;
    public int sortId;
    public string[] levelParams;

    [Rva(0x52acc0)] public SandboxV2LogisticsData() { }
}
