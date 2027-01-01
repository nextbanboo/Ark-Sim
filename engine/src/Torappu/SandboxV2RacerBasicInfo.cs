using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RacerBasicInfo
{
    public string racerId;
    public int sortId;
    public string racerTypeName;
    public string itemId;
    public List<int> attributeMaxValue;

    [Rva(0x52acc0)] public SandboxV2RacerBasicInfo() { }
}
