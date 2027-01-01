using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum FlexibleValueMeta
{
    NONE = 0,
    FIXED_SCHEMA = 1,
    NOT_REMOVABLE = 2,
    HIDE_INSPECTOR = 4,
    READ_ONLY = 8,
}
