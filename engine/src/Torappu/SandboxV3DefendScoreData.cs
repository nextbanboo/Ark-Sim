using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3DefendScoreData
{
    public int rarity;
    public int evolvePhase;
    public int level;
    public int grade;

    [Rva(0x52acc0)] public SandboxV3DefendScoreData() { }
}
