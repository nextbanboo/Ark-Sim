using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class GameDataConstsDB : Torappu.DB.ConstTable<GameDataConsts, GameDataConstsDB>
{
    [Rva(0x205dbc0)] public bool TryGetSubProfessionAttackType(string subProfessionId, out SubProfessionAttackType attackType) { throw new NoImpl(0x205dbc0); }
    [Rva(0x205dc90)] public GameDataConstsDB() { throw new NoImpl(0x205dc90); }
}
