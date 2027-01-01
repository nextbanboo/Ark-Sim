using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class LegionModeBuffDB : Torappu.DB.SimpleKVTable<Torappu.Battle.Legion.LegionModeBuffData, LegionModeBuffDB>
{
    public Dictionary<string, Torappu.Battle.Legion.LegionModeProfessionBuffDetail> m_professionBuffDetails;

    [Rva(0xb772f0)] public static bool GetData(string key, out Torappu.Battle.Legion.LegionModeProfessionBuffDetail data) { throw new NoImpl(0xb772f0); }
    [Rva(0xb773a0)] public void LoadIfNot(Dictionary<string, int> dataPartDict) { throw new NoImpl(0xb773a0); }
    [Rva(0xb77a10)] public override void OnInit() { throw new NoImpl(0xb77a10); }
    [Rva(0xb77a70)] public LegionModeBuffDB() { throw new NoImpl(0xb77a70); }
}
