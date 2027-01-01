using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Thorn2PolygonProjectile : SimpleProjectile
{
    public List<Tile> m_polygonRangeTiles;
    public ObjectPtr<Thorn2ExtraProjectile> m_extraAnchor;

    public List<Tile> polygonRangeTiles
    {
        [Rva(0x97bc90)] get { return m_polygonRangeTiles; }
    }
    [Rva(0x97b130)] public void AddRangeTiles(List<Tile> tiles) { throw new NoImpl(0x97b130); }
    [Rva(0x97b960)] public void _AddTileIfNot(Tile tile) { throw new NoImpl(0x97b960); }
    [Rva(0x97b7b0)] public override void OnProjectileStop() { throw new NoImpl(0x97b7b0); }
    [Rva(0x97b6c0)] public override void OnInit(float initHeight) { throw new NoImpl(0x97b6c0); }
    [Rva(0x97bbd0)] public Thorn2PolygonProjectile() { throw new NoImpl(0x97bbd0); }
}
