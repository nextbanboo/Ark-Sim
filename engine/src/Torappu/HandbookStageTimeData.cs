using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandbookStageTimeData
{
    public long timestamp;
    public HashSet<string> charSet;

    [Rva(0x52acc0)] public HandbookStageTimeData() { }
}
