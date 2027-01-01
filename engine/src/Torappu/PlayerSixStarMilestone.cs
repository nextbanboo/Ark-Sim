using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSixStarMilestone
{
    public int point;
    public Dictionary<string, PlayerSixStarMilestoneItem> rewards;

    [Rva(0x225f900)] public PlayerSixStarMilestone() { throw new NoImpl(0x225f900); }
}
