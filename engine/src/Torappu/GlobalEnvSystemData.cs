using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class GlobalEnvSystemData
{
    public string prefabKey;
    public Blackboard blackboard;

    [Rva(0x52acc0)] public GlobalEnvSystemData() { }
}
