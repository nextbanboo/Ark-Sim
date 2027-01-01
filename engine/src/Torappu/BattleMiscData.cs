using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BattleMiscData
{
    public Dictionary<string, LevelScenePair> levelScenePairs;
    public Dictionary<string, List<string>> effectBlacklist;
    public BattleMiscConfigs miscConfig;
    public Dictionary<string, ParticleEffectManagerConfig> particleEffectManagerConfigs;
    public Dictionary<string, List<string>> tileTypeDict;

    [Rva(0x1acb110)] public BattleMiscData() { throw new NoImpl(0x1acb110); }
}
