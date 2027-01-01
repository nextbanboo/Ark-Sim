using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SelfSelector : TargetSelector
{
    public int maxTargetNum
    {
        [Rva(0xa95390)] get { return 1; }
    }
    [Rva(0xa95160)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { var list=BattleController.AllocateEntityList_DISPOSE();list.Add(owner);return list; }
    [Rva(0xa95280)] public override List<Tile> FindTiles(Vector2 pos) { return null; }
    [Rva(0xa94f70)] public override bool CheckTargetIn(ILocatable target) { throw new NoImpl(0xa94f70); }
    [Rva(0xa952f0)] public SelfSelector() { throw new NoImpl(0xa952f0); }
}
