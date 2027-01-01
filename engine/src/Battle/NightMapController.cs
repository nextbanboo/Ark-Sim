using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class NightMapController : MapController
{
    public ListDict<Tile, int> m_buildableMarkTilesDict;
    public static string BRIGHT_TILE_KEYWORD;

    public override MapTags tag
    {
        [Rva(0x77b400)] get { throw new NoImpl(0x77b400); }
    }
    [Rva(0x77aaf0)] public override void Init(Map battleMap) { throw new NoImpl(0x77aaf0); }
    [Rva(0x77ae00)] public void RewriteTileOptions(Tile tile, AdvancedBuildableMask mask) { throw new NoImpl(0x77ae00); }
    [Rva(0x77b110)] public void _UpdateBrightTiles(Tile tile) { throw new NoImpl(0x77b110); }
    [Rva(0x77ad10)] public override void Reset() { throw new NoImpl(0x77ad10); }
    [Rva(0x77b2f0)] public NightMapController() { throw new NoImpl(0x77b2f0); }
    static NightMapController() { } // .cctor 0x77b280: static data is imported from original memory
}
