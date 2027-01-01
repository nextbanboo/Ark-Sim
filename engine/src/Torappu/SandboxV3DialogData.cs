using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3DialogData
{
    public string dialogId;
    public string avgId;

    [Rva(0x52acc0)] public SandboxV3DialogData() { }
}
