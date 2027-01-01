using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TowerSeason
{
    public string id;
    public long finishTs;
    public Dictionary<string, TowerSeasonMission> missions;
    public Dictionary<string, string[]> passWithGodCard;
    public Dictionary<string, TowerSeasonCardSquad[]> towerSlotsMap;
    public TowerSeasonPeriod period;

    [Rva(0x2265de0)] public TowerSeason() { throw new NoImpl(0x2265de0); }

    public partial class TowerSeasonMission
    {
        public int target;
        public int value;
        public bool hasRecv;

        [Rva(0x52acc0)] public TowerSeasonMission() { }
    }

    public partial class TowerSeasonCardSquad
    {
        public string godCardId;
        public PlayerSquadItem[] squad;

        [Rva(0x52acc0)] public TowerSeasonCardSquad() { }
    }

    public partial class TowerSeasonPeriod
    {
        public long termTs;
        public Dictionary<string, int> items;
        public int periodCurr;
        public int periodCount;

        [Rva(0x2265d50)] public TowerSeasonPeriod() { throw new NoImpl(0x2265d50); }
    }
}
