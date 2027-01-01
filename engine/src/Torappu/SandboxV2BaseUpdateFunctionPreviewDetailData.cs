using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2BaseUpdateFunctionPreviewDetailData
{
    public string funcId;
    public SandboxV2BaseUnlockFuncType unlockType;
    public string typeTitle;
    public string desc;
    public string icon;
    public bool darkMode;
    public int sortId;
    public SandboxV2BaseUnlockFuncDisplayType displayType;

    [Rva(0x52acc0)] public SandboxV2BaseUpdateFunctionPreviewDetailData() { }
}
