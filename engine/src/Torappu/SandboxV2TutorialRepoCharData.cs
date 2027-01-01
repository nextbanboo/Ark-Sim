using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2TutorialRepoCharData
{
    public int instId;
    public string charId;
    public EvolvePhase evolvePhase;
    public int level;
    public int favorPoint;
    public int potentialRank;
    public int mainSkillLv;
    public List<int> specSkillList;

    [Rva(0x52acc0)] public SandboxV2TutorialRepoCharData() { }
}
