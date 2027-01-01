using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandbookInfoDB : Torappu.DB.ConstTable<HandbookInfoTable, HandbookInfoDB>
{
    public HashSet<string> m_audioNpcSet;

    [Rva(0x205eca0)] public override void OnInit() { throw new NoImpl(0x205eca0); }
    [Rva(0x205ee30)] public bool TryGetName(string key, out string name) { throw new NoImpl(0x205ee30); }
    [Rva(0x205eb50)] public HandbookStageTimeData GetNearestStageTimeData(long timeStamp) { throw new NoImpl(0x205eb50); }
    [Rva(0x205e8e0)] public bool CheckCharAvailable(string charId) { throw new NoImpl(0x205e8e0); }
    [Rva(0x205eaa0)] public bool CheckIfNpcHasAudio(string npcId) { throw new NoImpl(0x205eaa0); }
    [Rva(0x205ef60)] public HandbookInfoDB() { throw new NoImpl(0x205ef60); }
}
