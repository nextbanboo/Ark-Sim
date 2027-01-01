using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum LifeType : byte
{
    IMMEDIATELY = 0,
    LIMITED = 1,
    INFINITY = 2,
    CUSTOM = 3,
}
