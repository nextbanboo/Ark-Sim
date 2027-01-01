using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ExploreStageDifficultyData
{
    public string difficultyId;
    public int difficultyLevel;
    public List<string> unlockCondDescList;
    public string difficultyDesc;
    public float difficultyFactor;
    public List<string> runeIdList;

    [Rva(0x52acc0)] public SandboxV3ExploreStageDifficultyData() { }
}
