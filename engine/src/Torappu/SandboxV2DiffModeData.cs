using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2DiffModeData
{
    public string title;
    public string desc;
    public List<string> buffList;
    public string detailList;
    public int sortId;

    [Rva(0x52acc0)] public SandboxV2DiffModeData() { }
}
