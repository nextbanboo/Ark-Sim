using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerDungeon
{
    public Dictionary<string, PlayerStage> stages;
    public ListDict<string, PlayerZone> zones;
    public Dictionary<string, PlayerSpecialStage> cowLevel;
    public Dictionary<string, PlayerHiddenStage> hideStages;
    public List<string> mainlineBannedStages;
    public PlayerSixStar sixStar;

    [Rva(0x2259ef0)] public PlayerDungeon() { throw new NoImpl(0x2259ef0); }
}
