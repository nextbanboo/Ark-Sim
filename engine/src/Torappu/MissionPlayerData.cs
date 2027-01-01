using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class MissionPlayerData
{
    public MissionPlayerDataGroup missions;
    public MissionDailyRewards missionRewards;
    public Dictionary<string, MissionGroupState> missionGroups;
    public string pinnedSpecialOperator;

    [Rva(0x224b740)] public MissionPlayerData() { throw new NoImpl(0x224b740); }

    public enum MissionGroupState
    {
        Uncomplete = 0,
        Complete = 1,
    }
}
