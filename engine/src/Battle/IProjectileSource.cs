using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IProjectileSource
{
    void GatherProjectiles(List<string> projectiles);
}
