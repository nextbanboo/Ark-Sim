using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3RelicData
{
    public string relicId;
    public List<SandboxV3RelicPart> parts;

    [Rva(0x52acc0)] public SandboxV3RelicData() { }
}
