using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BuildScoreData
{
    public string itemId;
    public SandboxV3BuildScoreType paramType;
    public int buildScore;
    public int sortId;

    [Rva(0x52acc0)] public SandboxV3BuildScoreData() { }
}
