using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act5FunRoundData
{
    public string roundId;
    public string stageId;
    public bool enemyPredefined;
    public int round;
    public float enemyPoint;
    public float enemyScoreRandom;
    public int minType;
    public int maxType;
    public int choiceCount;
    public string choiceId1;
    public string choiceId2;
    public string choiceId3;
    public string choiceId4;
    public bool enableSideTarget;

    [Rva(0x52acc0)] public Act5FunRoundData() { }
}
