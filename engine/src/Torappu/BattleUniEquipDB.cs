using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BattleUniEquipDB : Torappu.DB.SimpleKVTable<BattleEquipPack, BattleUniEquipDB>
{
    [Rva(0x2050780)] public BattleUniEquipDB() { throw new NoImpl(0x2050780); }
}
