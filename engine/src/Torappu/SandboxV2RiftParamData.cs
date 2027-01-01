using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RiftParamData
{
    public string id;
    public string desc;
    public string iconId;
    public string bkColor;

    [Rva(0x52acc0)] public SandboxV2RiftParamData() { }
}
