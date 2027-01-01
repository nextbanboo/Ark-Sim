using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharmDB : Torappu.DB.ConstTable<CharmData, CharmDB>
{
    public Dictionary<string, CharmItemData> m_charmDic;

    [Rva(0x2056f10)] public override void OnInit() { throw new NoImpl(0x2056f10); }
    [Rva(0x2056e30)] public CharmItemData GetCharmDataById(string id) { throw new NoImpl(0x2056e30); }
    [Rva(0x2057080)] public CharmDB() { throw new NoImpl(0x2057080); }
}
