using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core;

public abstract partial class ABSSequentiable
{
    public TweenType tweenType;
    public float sequencedPosition;
    public float sequencedEndPosition;
    public TweenCallback onStart;

    [Rva(0x52acc0)] public ABSSequentiable() { }
}
