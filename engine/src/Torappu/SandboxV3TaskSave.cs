using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3TaskSave
{
    public SandboxV3TaskClaimedSave current;
    public List<SandboxV3TaskOption> options;
    public List<string> finished;
    public int refreshTimes;

    public bool isValid
    {
        [Rva(0x22632a0)] get { throw new NoImpl(0x22632a0); }
    }
    [Rva(0x52acc0)] public SandboxV3TaskSave() { }
}
