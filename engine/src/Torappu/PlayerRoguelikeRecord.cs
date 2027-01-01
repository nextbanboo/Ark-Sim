using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelikeRecord
{
    public int passedZone;
    public int moveTimes;
    public int battleNormalTimes;
    public int battleEliteTimes;
    public int battleBossTimes;
    public int holdRelicCount;
    public int recruitChars;
    public string initialRelic;
    public int totalSeconds;
    public string ending;
    public bool isDead;
    public int totalScore;
    public List<string> unlockRelic;
    public List<string> unlockMode;

    [Rva(0x225d8b0)] public PlayerRoguelikeRecord() { throw new NoImpl(0x225d8b0); }
}
