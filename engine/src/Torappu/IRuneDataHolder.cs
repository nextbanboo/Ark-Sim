using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface IRuneDataHolder
{
    void ForeachRuneData(Action<RuneData> visitor);
    void ForeachPackedRuneData(Action<RuneTable.PackedRuneData> visitor);
}
