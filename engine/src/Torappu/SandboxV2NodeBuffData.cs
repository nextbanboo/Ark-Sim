using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2NodeBuffData
{
    public string runeId;
    public string name;
    public string description;
    public string extra;
    public string iconId;

    [Rva(0x52acc0)] public SandboxV2NodeBuffData() { }
}
