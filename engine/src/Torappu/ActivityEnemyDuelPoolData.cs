using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelPoolData
{
    public string enemyId;
    public float poolNormal;
    public float poolSmallEnemy;
    public float poolBoss;
    public float poolMusic;
    public float poolNoSurpriseEnemy;
    public float poolGiantBoss;
    public float poolAntiGiantBoss;

    [Rva(0x52acc0)] public ActivityEnemyDuelPoolData() { }
}
