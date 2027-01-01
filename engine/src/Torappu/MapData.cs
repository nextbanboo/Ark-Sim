using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class MapData
{
    public short[,] map;
    public TileData[] tiles;
    public Edge[] blockEdges;
    public string[] tags;
    public MapEffectData[] effects;
    public string[] layerRects;

    public int width
    {
        [Rva(0x24700f0)] get { throw new NoImpl(0x24700f0); }
    }
    public int height
    {
        [Rva(0x24700c0)] get { throw new NoImpl(0x24700c0); }
    }
    public TileData this[int r, int c]
    {
        [Rva(0x2470030)] get { throw new NoImpl(0x2470030); }
    }
    public TileData this[GridPosition pos]
    {
        [Rva(0x246ffa0)] get { throw new NoImpl(0x246ffa0); }
    }
    [Rva(0x246ff10)] public MapData() { throw new NoImpl(0x246ff10); }

    public partial class Edge
    {
        public GridPosition pos;
        public SharedConsts.Direction direction;
        public MotionMask blockMask;

        [Rva(0x52acc0)] public Edge() { }
    }
}
