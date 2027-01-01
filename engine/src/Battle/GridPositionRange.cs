using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class GridPositionRange : Range
{
    public List<GridPosition> _gridPositions;

    public override bool extendable
    {
        [Rva(0xa19190)] get { return false; }
        [Rva(0xa191f0)] set { }
    }
    public List<GridPosition> gridPosition
    {
        [Rva(0xa20e40)] get { return _gridPositions; }
    }
    [Rva(0xa204f0)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 mapPos, TargetOptions options, Func<Entity, bool> validator) { var result=BattleController.AllocateEntityList_DISPOSE();var p=GridPosition.FromVectorPosition(mapPos);foreach(var d in _gridPositions){if(!Map.instance.CheckGridValid(p+d))continue;using(var es=Map.instance.GetTile(p+d).GetEntities_DISPOSE()){foreach(var e in es)if(options.VerifyTarget(e,false)&&(validator==null||validator(e)))result.Add(e);}}return result; }
    [Rva(0xa20a10)] public override List<Tile> FindTiles(Vector2 mapPos, Func<Tile, bool> validator) { var list = new List<Tile>(); var center = GridPosition.FromVectorPosition(mapPos); foreach (var p in _gridPositions) if (Map.instance.CheckGridValid(center + p)) { var tile = Map.instance.GetTile(center + p); if (validator(tile)) list.Add(tile); } return list; }
    [Rva(0xa20250)] public override bool CheckTargetIn(ILocatable target) { throw new NoImpl(0xa20250); }
    [Rva(0xa19110)] public override void OnInit(Options options) { }
    [Rva(0xa20d00)] public override void UpdateExtend(FP extend, bool force) { }
    [Rva(0xa20d80)] public GridPositionRange() { throw new NoImpl(0xa20d80); }
}
