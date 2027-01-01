using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DirectionTile : Tile
{
    public SharedConsts.Direction m_tileDirection;
    public const string DEFAULT_DIRECTION = "left";

    public SharedConsts.Direction tileDirection
    {
        [Rva(0x9054e0)] get { return m_tileDirection; }
    }
    [Rva(0x905370)] public override void Init(TileData tileData, GridPosition pos) { throw new NoImpl(0x905370); }
    [Rva(0x905470)] public DirectionTile() { throw new NoImpl(0x905470); }
}
