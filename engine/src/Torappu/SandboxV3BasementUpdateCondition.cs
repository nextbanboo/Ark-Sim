using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BasementUpdateCondition
{
    public string desc;
    public string limitCond;
    public string[] param;

    [Rva(0x52acc0)] public SandboxV3BasementUpdateCondition() { }
}
