using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandbookDisplayCondition
{
    public string charId;
    public string conditionCharId;
    public DisplayType type;

    [Rva(0x52acc0)] public HandbookDisplayCondition() { }

    public enum DisplayType
    {
        DISPLAY_IF_CHAREXIST = 0,
        INVISIBLE_IF_CHAREXIST = 1,
    }
}
