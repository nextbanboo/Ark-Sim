using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSixStar
{
    public Dictionary<string, PlayerSixStarStage> stages;
    public Dictionary<string, PlayerSixStarMilestone> groups;

    [Rva(0x225fa20)] public PlayerSixStar() { throw new NoImpl(0x225fa20); }
}
