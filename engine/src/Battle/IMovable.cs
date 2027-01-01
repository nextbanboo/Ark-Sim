using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IMovable : ILocatable
{
    float moveSpeed { get; }
    MotionMode pathMotionMode { get; }
    SideType side { get; }
    Vector2 footMapPosition { get; }
    Vector2 offsetMapPosition { get; }
    bool canMove { get; }
}
