using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerTroop
{
    public int troopCapacity;
    public int curSquadCount;
    public int curCharInstCount;
    public Dictionary<string, PlayerSquad> squads;
    public Dictionary<string, PlayerCharacter> chars;
    public Dictionary<string, PlayerHandBookAddon> addon;
    public Dictionary<string, Dictionary<string, CharMissionState>> charMission;
    public Dictionary<string, Dictionary<string, Dictionary<string, PlayerSpecialOperatorNode>>> spOperator;

    [Rva(0x2260e50)] public PlayerTroop() { throw new NoImpl(0x2260e50); }

    public enum CharMissionState
    {
        UNCOMPLETE = 0,
        FULLFILLED = 1,
        COMPLETE = 2,
    }
}
