using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelNpcData
{
    public string npcId;
    public string avatarId;
    public string name;
    public float priority;
    public EnemyDuelBetStrategy specialStrategy;
    public float npcProb;
    public float defaultEnemyScore;
    public float allinProb;

    [Rva(0x52acc0)] public ActivityEnemyDuelNpcData() { }
}
