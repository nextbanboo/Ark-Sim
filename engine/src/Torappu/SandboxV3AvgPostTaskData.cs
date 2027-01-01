using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3AvgPostTaskData
{
    public string taskId;
    public string avgId;
    public string questId;

    [Rva(0x52acc0)] public SandboxV3AvgPostTaskData() { }
}
