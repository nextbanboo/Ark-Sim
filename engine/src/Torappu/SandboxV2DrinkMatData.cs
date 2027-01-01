using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2DrinkMatData
{
    public string id;
    public SandboxPermItemType type;
    public int count;

    [Rva(0x52acc0)] public SandboxV2DrinkMatData() { }
}
