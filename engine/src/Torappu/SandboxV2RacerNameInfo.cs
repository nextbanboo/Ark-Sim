using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RacerNameInfo
{
    public string nameId;
    public SandboxV2RacerNameType nameType;
    public string nameDesc;

    [Rva(0x52acc0)] public SandboxV2RacerNameInfo() { }
}
