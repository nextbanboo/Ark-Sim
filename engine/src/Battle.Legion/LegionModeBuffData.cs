using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Legion;

public partial class LegionModeBuffData
{
    public List<LegionModeBuffDataPart> dataParts;

    [Rva(0x52acc0)] public LegionModeBuffData() { }

    public partial class LegionModeBuffDataPart {
    } // Empty shell: not translated
}
