using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxArchiveQuestZoneData
{
    public string zoneId;
    public string zoneName;
    public string zoneBgPicId;
    public string zoneNameIdEn;

    [Rva(0x52acc0)] public SandboxArchiveQuestZoneData() { }
}
