using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3TempCharData
{
    public string charId;
    public int level;
    public EvolvePhase evolvePhase;
    public int mainSkillLevel;
    public int specializeLevel;
    public int potentialRank;
    public int favorPoint;
    public string skinId;

    [Rva(0x52acc0)] public ActMultiV3TempCharData() { }
}
