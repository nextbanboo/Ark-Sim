using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public abstract partial class AbstractProjectileEmitter : AbilityStandard.Behaviour, IProjectileSource
{
    public abstract void GatherProjectiles(List<string> projectiles);
    [Rva(0x1093800)] public AbstractProjectileEmitter() { throw new NoImpl(0x1093800); }
}
