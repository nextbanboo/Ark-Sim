using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BagItemTypeData
{
    public SandboxV3BagItemType bagItemType;
    public string bagItemTypeName;
    public int sortId;
    public string bagItemTypePic;

    [Rva(0x52acc0)] public SandboxV3BagItemTypeData() { }
}
