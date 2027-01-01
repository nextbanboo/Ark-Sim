using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkventRangeData
{
    public ArkventRangeType type;
    public Vector3 position;
    public Vector3 bounds;

    [Rva(0x52acc0)] public ArkventRangeData() { }
}
