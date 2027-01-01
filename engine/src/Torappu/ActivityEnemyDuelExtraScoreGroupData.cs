using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelExtraScoreGroupData
{
    public string modeId;
    public List<ActivityEnemyDuelExtraScoreData> data;

    [Rva(0x52acc0)] public ActivityEnemyDuelExtraScoreGroupData() { }
}
