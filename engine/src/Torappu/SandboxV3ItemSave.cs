using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ItemSave
{
    public string itemId;
    public int cnt;

    [Rva(0x52acc0)] public SandboxV3ItemSave() { }
}
