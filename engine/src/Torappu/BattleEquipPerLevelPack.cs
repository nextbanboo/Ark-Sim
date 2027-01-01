using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BattleEquipPerLevelPack
{
    public int equipLevel;
    public List<BattleUniEquipData> parts;
    public Blackboard attributeBlackboard;
    public Dictionary<string, Blackboard> tokenAttributeBlackboard;

    [Rva(0x2464230)] public BattleEquipPerLevelPack() { throw new NoImpl(0x2464230); }
}
