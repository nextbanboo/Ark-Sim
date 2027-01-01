using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BattleEquipPack
{
    public List<BattleEquipPerLevelPack> phases;

    [Rva(0x24641a0)] public BattleEquipPack() { throw new NoImpl(0x24641a0); }
}
