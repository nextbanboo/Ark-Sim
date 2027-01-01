using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class MissionDailyRewards
{
    public int dailyPoint;
    public int weeklyPoint;
    public Dictionary<string, Dictionary<string, int>> rewards;

    [Rva(0x224afd0)] public MissionDailyRewards() { throw new NoImpl(0x224afd0); }
}
