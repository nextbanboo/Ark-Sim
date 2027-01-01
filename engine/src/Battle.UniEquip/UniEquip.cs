using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.UniEquip;

public partial class UniEquip
{
    public BattleUniEquipData m_eData;

    public BattleUniEquipData eData
    {
        [Rva(0xf502a0)] get { return m_eData; }
    }
    [Rva(0xf50220)] public UniEquip(BattleUniEquipData data) { throw new NoImpl(0xf50220); }
    protected UniEquip() { } // Placeholder: for subclasses and for loading snapshots
}
