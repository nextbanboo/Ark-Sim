using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class MTileBlackboardAssign : BasicMapRune
{
    [Rva(0xdbaa30)] public override void DoPreprocessTile(ref Torappu.TileData tData, Torappu.GridPosition pos, Torappu.Battle.Tile tile) { throw new NoImpl(0xdbaa30); }
    [Rva(0xdbab20)] public MTileBlackboardAssign() { }
}
