using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface ITileBuildableChecker
{
    [Rva(0x90a050)] bool IsCharacterBuildableOnTile(Tile tile, BattleCharacterData sourceData) { throw new NoImpl(0x90a050); }
    [Rva(0x5477a0)] bool IsTileBuildable(Tile tile) { return true; }
}
