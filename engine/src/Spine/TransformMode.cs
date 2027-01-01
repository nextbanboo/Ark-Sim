using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public enum TransformMode
{
    Normal = 0,
    OnlyTranslation = 7,
    NoRotationOrReflection = 1,
    NoScale = 2,
    NoScaleOrReflection = 6,
}
