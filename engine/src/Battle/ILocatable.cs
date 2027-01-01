using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface ILocatable
{
    Vector2 mapPosition { get; }
    Vector3 mapPositionV3 { get; }
    Vector3 worldPosition { get; }
    GridPosition gridPosition { get; }
    Vector2 faceTo { get; }
    float height { get; }
}
