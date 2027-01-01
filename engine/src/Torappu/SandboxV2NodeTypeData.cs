using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2NodeTypeData
{
    public SandboxV2NodeType nodeType;
    public string name;
    public string iconId;

    [Rva(0x52acc0)] public SandboxV2NodeTypeData() { }
}
