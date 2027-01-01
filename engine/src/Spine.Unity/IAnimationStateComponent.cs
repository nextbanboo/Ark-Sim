using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial interface IAnimationStateComponent
{
    AnimationState AnimationState { get; }
}
