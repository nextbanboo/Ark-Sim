using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class GlobalRange : Range
{
    public override bool extendable
    {
        [Rva(0xa20190)] get { return false; }
        [Rva(0xa201f0)] set { }
    }
    [Rva(0xa1fb60)] public override bool CheckTargetIn(ILocatable target) { return true; }
    [Rva(0xa1fbd0)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 mapPos, TargetOptions options, Func<Entity, bool> validator) { var result=BattleController.AllocateEntityList_DISPOSE();for(int i=0;i<BattleController.instance.unitManager.allUnits.count;i++){var t=BattleController.instance.unitManager.allUnits[i];if(t!=null&&t.isValid&&t.alive&&options.VerifyTarget(t,false)&&(validator==null||validator(t))){result.Add(t);if(result.Count>=128)return result;}}return result; }
    [Rva(0xa1fea0)] public override List<Tile> FindTiles(Vector2 mapPos, Func<Tile, bool> validator) { var tiles=new List<Tile>();var map=Map.instance;for(int r=0;r<map.height;r++)for(int c=0;c<map.width;c++){var t=map[r,c];if(validator==null||validator(t))tiles.Add(t);}return tiles; }
    [Rva(0xa20030)] public override void OnInit(Options options) { }
    [Rva(0xa200b0)] public override void UpdateExtend(FP extend, bool force) { }
    [Rva(0xa20130)] public GlobalRange() { throw new NoImpl(0xa20130); }
}
