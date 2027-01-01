using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BasementUpdateFunctionPreviewDetailData
{
    public string funcId;
    public SandboxV3BasementUnlockFuncType unlockType;
    public string typeTitle;
    public string desc;
    public string icon;
    public bool darkMode;
    public int sortId;
    public SandboxV3BasementUnlockFuncDisplayType displayType;

    [Rva(0x52acc0)] public SandboxV3BasementUpdateFunctionPreviewDetailData() { }
}
