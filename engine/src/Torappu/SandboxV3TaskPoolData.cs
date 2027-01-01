using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3TaskPoolData
{
    public string poolId;
    public List<SandboxV3TaskPoolWeightItem> taskWeights;

    [Rva(0x257a170)] public SandboxV3TaskPoolData() { throw new NoImpl(0x257a170); }
}
