using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3TrapTypeData
{
    public SandboxV3TrapType trapType;
    public string typeName;
    public string typeImg;
    public int sortId;
    public string tagColor;

    [Rva(0x52acc0)] public SandboxV3TrapTypeData() { }
}
