using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public enum TileTypesMask
{
    NONE = 0,
    DEFAULT = 1,
    HOLE = 2,
    END = 4,
    START = 8,
    FAKE_HIGHLAND = 16,
    RESPAWN_ABNORMAL = 32,
}
