using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BaseTrapTypeData
{
    public SandboxV3BaseTrapType trapType;
    public string typeName;
    public string iconId;
    public int sortId;

    [Rva(0x52acc0)] public SandboxV3BaseTrapTypeData() { }
}
