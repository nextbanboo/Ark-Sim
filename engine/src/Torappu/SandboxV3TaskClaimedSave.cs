using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3TaskClaimedSave
{
    public string taskId;
    public List<SandboxV3ItemSave> rewards;
    public List<int> progress;

    public bool isValid
    {
        [Rva(0x71f890)] get { throw new NoImpl(0x71f890); }
    }
    [Rva(0x52acc0)] public SandboxV3TaskClaimedSave() { }
}
