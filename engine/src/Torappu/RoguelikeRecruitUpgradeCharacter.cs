using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RoguelikeRecruitUpgradeCharacter : PlayerCharacter
{
    public int population;
    public int isAddition;
    public int isElite;
    public int isFree;
    public int upgradePhase;
    public bool upgradeLimited;

    [Rva(0x2477090)] public RoguelikeRecruitUpgradeCharacter() { throw new NoImpl(0x2477090); }
}
