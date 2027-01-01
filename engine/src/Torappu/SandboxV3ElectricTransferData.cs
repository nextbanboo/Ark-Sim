using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ElectricTransferData
{
    public string itemId;
    public SandboxV3ElectricTransferType calType;
    public string attackRange;
    public RangeData attackRangeData;
    public string skillParam;
    public List<string> supplyType;
    public Dictionary<string, float> powerOutput;

    [Rva(0x52acc0)] public SandboxV3ElectricTransferData() { }
}
