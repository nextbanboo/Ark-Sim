using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IGraphicFollowSource
{
    bool isAlive { get; }
    Vector3 worldPosition { get; }
}
