using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BlockedEdge : VisualObject
{
    public MapData.Edge _data;
    public SpriteRenderer _sprite;

    [Rva(0x900bc0)] public void SetData(MapData.Edge data) { throw new NoImpl(0x900bc0); }
    [Rva(0x900e20)] public void _InitCollider() { throw new NoImpl(0x900e20); }
    [Rva(0x900af0)] public void ClearGraphic() { throw new NoImpl(0x900af0); }
    [Rva(0x900ee0)] public BlockedEdge() { throw new NoImpl(0x900ee0); }
}
