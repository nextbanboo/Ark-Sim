using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IExcludeTarget
{
    void AddExcludeTarget(Entity target);
    void ClearExcludeTarget();
}
