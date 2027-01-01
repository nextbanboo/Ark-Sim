using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core.Enums;

public enum OperationType
{
    Complete = 0,
    Despawn = 1,
    Flip = 2,
    Goto = 3,
    Pause = 4,
    Play = 5,
    PlayForward = 6,
    PlayBackwards = 7,
    Rewind = 8,
    SmoothRewind = 9,
    Restart = 10,
    TogglePause = 11,
    IsTweening = 12,
}
