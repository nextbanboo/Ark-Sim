using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxArchiveAchievementData
{
    public string id;
    public List<string> achievementType;
    public int raritySortId;
    public int sortId;
    public string name;
    public string desc;

    [Rva(0x52acc0)] public SandboxArchiveAchievementData() { }
}
