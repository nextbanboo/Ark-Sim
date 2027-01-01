using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BaseTrapDeployData
{
    public int baseLevel;
    public int maxDeployCnt;

    [Rva(0x52acc0)] public SandboxV3BaseTrapDeployData() { }
}
