using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class EPBreakBuffDB : Torappu.DB.SimpleKVTable<EPBreakBuffData, EPBreakBuffDB>
{
    [Rva(0xb732d0)] public bool GetBreakData(ElementType elementType, out EPBreakBuffData data) { return TryGetValue(elementType.ToString(),out data); }
    [Rva(0xb733c0)] public List<EPBreakBuffData> GetDataList_Dispose() { throw new NoImpl(0xb733c0); }
    [Rva(0xb735b0)] public EPBreakBuffDB() { throw new NoImpl(0xb735b0); }
}
