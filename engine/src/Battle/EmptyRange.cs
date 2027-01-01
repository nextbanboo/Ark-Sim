using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class EmptyRange : Range
{
    public override bool extendable
    {
        [Rva(0xa1ca80)] get { return false; }
        [Rva(0xa1cae0)] set { }
    }
    [Rva(0xa1c740)] public override bool CheckTargetIn(ILocatable target) { return false; }
    [Rva(0xa1c7b0)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 mapPos, TargetOptions options, Func<Entity, bool> validator) { return null; }
    [Rva(0xa1c890)] public override List<Tile> FindTiles(Vector2 mapPos, Func<Tile, bool> validator) { return null; }
    [Rva(0xa1c920)] public override void OnInit(Options options) { }
    [Rva(0xa1c9a0)] public override void UpdateExtend(FP extend, bool force) { }
    [Rva(0xa1ca20)] public EmptyRange() { throw new NoImpl(0xa1ca20); }
}
