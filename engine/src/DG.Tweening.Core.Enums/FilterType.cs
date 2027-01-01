using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core.Enums;

public enum FilterType
{
    All = 0,
    TargetOrId = 1,
    TargetAndId = 2,
    AllExceptTargetsOrIds = 3,
    DOGetter = 4,
}
