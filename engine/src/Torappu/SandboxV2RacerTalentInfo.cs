using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RacerTalentInfo
{
    public string talentId;
    public SandboxV2RacerTalentType talentType;
    public string talentIconId;
    public string desc;

    [Rva(0x52acc0)] public SandboxV2RacerTalentInfo() { }
}
