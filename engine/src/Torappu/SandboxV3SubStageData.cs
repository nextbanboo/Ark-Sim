using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3SubStageData
{
    public string subStageId;
    public string levelId;
    public int typeMask;
    public string mapPreviewId;

    [Rva(0x52acc0)] public SandboxV3SubStageData() { }
}
