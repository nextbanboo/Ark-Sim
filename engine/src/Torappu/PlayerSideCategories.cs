using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class PlayerSideCategories
{
    [Rva(0x6a46f80)] public static PlayerSideMask ToMask(PlayerSide playerSide) { if(playerSide==PlayerSide.DEFAULT)return PlayerSideMask.ALL;if(playerSide==PlayerSide.E_NUM)return PlayerSideMask.NONE;return (PlayerSideMask)(byte)(1<<(int)playerSide); }
    [Rva(0x6a46fa0)] public static PlayerSide ToSide(PlayerSideMask mask) { throw new NoImpl(0x6a46fa0); }
    [Rva(0x6a46f30)] public static bool CheckBelongToMask(PlayerSide playerSide, PlayerSideMask mask) { if(playerSide==PlayerSide.DEFAULT || mask==PlayerSideMask.ALL) return true; if(playerSide==PlayerSide.INVALID||playerSide==PlayerSide.E_NUM||mask==PlayerSideMask.NONE) return false; int bit=1<<(int)playerSide; return ((int)mask & bit)==bit; }
    [Rva(0x6a46f60)] public static PlayerSide Next(PlayerSide side, PlayerSide clampAt) { throw new NoImpl(0x6a46f60); }
}
