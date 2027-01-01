using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2BuildingNodeScoreData
{
    public string nodeId;
    public int sortId;
    public int limitScore;

    [Rva(0x52acc0)] public SandboxV2BuildingNodeScoreData() { }
}
