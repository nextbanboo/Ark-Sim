using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LShuffleDeckCost : BasicLevelRune
{
    [Rva(0xdaa7a0)] public LShuffleDeckCost() { }
    public override Rune.RuneTarget targetMask { [Rva(0xdaa800)] get { throw new NoImpl(0xdaa800); } }
    [Rva(0xdaa3f0)] public override void PreprocessBattlePlayerData(Torappu.Battle.BattlePlayerData playerData) { throw new NoImpl(0xdaa3f0); }
    [Rva(0xdaa6b0)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xdaa6b0); }
    [Rva(0xdaa740)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xdaa740); }
}
