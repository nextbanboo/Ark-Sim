using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Tiles;

public partial class RootTileSelector : TargetSelector
{
    [Rva(0xe538a0)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { return BattleController.AllocateEntityList_DISPOSE(); }
    [Rva(0xe53940)] public override List<Tile> FindTiles(Vector2 pos) { return new List<Tile> { Map.instance.GetTile(GridPosition.FromVectorPosition(pos)) }; }
    [Rva(0xe53830)] public override bool CheckTargetIn(ILocatable target) { return true; }
    [Rva(0xe53a80)] public RootTileSelector() { throw new NoImpl(0xe53a80); }
}
