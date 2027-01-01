using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelikeStatus
{
    public string uuid;
    public int level;
    public int exp;
    public int hp;
    public int gold;
    public int squadCapacity;
    public int populationCost;
    public int populationMax;
    public PlayerRoguelikeCursor cursor;
    public int perfectWinStreak;
    public string mode;
    public string ending;
    public int showBattleCharInstId;
    public long startTime;
    public long endTime;

    [Rva(0x225d970)] public PlayerRoguelikeStatus() { throw new NoImpl(0x225d970); }
}
