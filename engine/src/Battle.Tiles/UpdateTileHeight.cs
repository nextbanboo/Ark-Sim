using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Torappu.Battle.Action;

namespace Torappu.Battle.Tiles;

public partial class UpdateTileHeight : Tile.Behaviour
{
    public float _heightOffset;

    [Rva(0xe64210)] public override void ImportInit(Tile tile) { base.ImportInit(tile); tile.AddBaseHeight(_heightOffset); }
    [Rva(0xe642b0)] public override void Init(Tile tile) { base.Init(tile); tile.AddBaseHeight(_heightOffset); }
    [Rva(0xe64360)] public UpdateTileHeight() { throw new NoImpl(0xe64360); }
}
