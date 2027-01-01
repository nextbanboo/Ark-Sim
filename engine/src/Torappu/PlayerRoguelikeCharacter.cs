using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelikeCharacter : PlayerCharacter
{
    public int upgradePhase;
    public bool upgradeLimited;
    public int isAddition;
    public int isElite;
    public int isFree;

    [Rva(0x225d2b0)] public PlayerRoguelikeCharacter() { throw new NoImpl(0x225d2b0); }
}
