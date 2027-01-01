using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ToolkitContentData
{
    public string contentItemId;
    public int contentCntMin;
    public int contentCntMax;

    [Rva(0x52acc0)] public SandboxV3ToolkitContentData() { }
}
