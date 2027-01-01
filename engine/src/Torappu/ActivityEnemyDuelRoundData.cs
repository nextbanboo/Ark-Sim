using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelRoundData
{
    public string roundId;
    public string modeId;
    public int guessTime;
    public int round;
    public bool enemyPredefined;
    public int roundScore;
    public float enemyScore;
    public float enemyScoreRandom;
    public int enemySideMinLeft;
    public int enemySideMaxLeft;
    public int enemySideMinRight;
    public int enemySideMaxRight;
    public string enemyPoolLeft;
    public string enemyPoolRight;
    public bool canSkip;
    public bool canAllIn;

    [Rva(0x52acc0)] public ActivityEnemyDuelRoundData() { }
}
