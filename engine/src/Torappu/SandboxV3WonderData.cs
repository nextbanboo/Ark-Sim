using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3WonderData
{
    public string wonderId;
    public string wonderName;
    public int sortId;

    [Rva(0x52acc0)] public SandboxV3WonderData() { }
}
