using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TowerOuter
{
    public Dictionary<string, int> training;
    public Dictionary<string, TowerData> towers;
    public int hasTowerPass;
    public Dictionary<string, string[]> pickedCardMap;
    public TowerTactical tactical;
    public TowerGameStrategy strategy;
    public PlayerSquadItem[] squad;

    [Rva(0x2265bf0)] public TowerOuter() { throw new NoImpl(0x2265bf0); }

    public partial class TowerData
    {
        public int best;
        public List<int> reward;
        public bool isHardValid;
        public int hardBest;
        public bool canSweep;
        public bool canSweepHard;

        [Rva(0x2265b60)] public TowerData() { throw new NoImpl(0x2265b60); }
    }
}
