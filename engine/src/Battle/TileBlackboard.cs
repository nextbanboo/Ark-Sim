using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Torappu.Battle.Action;

namespace Torappu.Battle;

public partial class TileBlackboard : Tile.Behaviour
{
    public List<Blackboard.DataPair> _blackboardPairs;

    [Rva(0x915550)] public override void Init(Tile tile) { base.Init(tile); tile.EnsureBlackboard(); blackboard.AddRange(_blackboardPairs); }
    [Rva(0x915600)] public TileBlackboard() { throw new NoImpl(0x915600); }
}
