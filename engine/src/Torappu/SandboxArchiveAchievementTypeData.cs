using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxArchiveAchievementTypeData : IComparable<SandboxArchiveAchievementTypeData>
{
    public string achievementType;
    public string name;
    public int sortId;

    [Rva(0x2574920)] public int CompareTo(SandboxArchiveAchievementTypeData other) { throw new NoImpl(0x2574920); }
    [Rva(0x52acc0)] public SandboxArchiveAchievementTypeData() { }
}
