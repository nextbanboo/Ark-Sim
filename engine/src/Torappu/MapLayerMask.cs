using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum MapLayerMask : byte
{
    ALL = 0,
    LAYER_A = 2,
    LAYER_B = 4,
    LAYER_C = 8,
    LAYER_D = 16,
    NONE = 255,
}
