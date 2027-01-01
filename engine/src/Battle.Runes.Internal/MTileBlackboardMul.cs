using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class MTileBlackboardMul : BasicMapRune
{
    public override int priorityQueue { [Rva(0xdbad10)] get { throw new NoImpl(0xdbad10); } }
    [Rva(0xdbabc0)] public override void DoPreprocessTile(ref Torappu.TileData tData, Torappu.GridPosition pos, Torappu.Battle.Tile tile) { throw new NoImpl(0xdbabc0); }
    [Rva(0xdbac70)] public MTileBlackboardMul() { }
}
