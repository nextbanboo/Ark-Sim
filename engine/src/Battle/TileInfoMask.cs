using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public enum TileInfoMask
{
    DEFAULT = 1,
    PROJECTILE_TRAP_VALID = 2,
    FIRST_REVEALED = 4,
    KEEP_REVEALED = 8,
}
