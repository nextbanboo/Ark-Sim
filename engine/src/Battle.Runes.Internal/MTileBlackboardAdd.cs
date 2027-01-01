using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class MTileBlackboardAdd : BasicMapRune
{
    [Rva(0xdba8e0)] public override void DoPreprocessTile(ref Torappu.TileData tData, Torappu.GridPosition pos, Torappu.Battle.Tile tile) { throw new NoImpl(0xdba8e0); }
    [Rva(0xdba990)] public MTileBlackboardAdd() { }
}
