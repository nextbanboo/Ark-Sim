using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening;

public partial interface IDOTweenInit
{
    IDOTweenInit SetCapacity(int tweenersCapacity, int sequencesCapacity);
}
