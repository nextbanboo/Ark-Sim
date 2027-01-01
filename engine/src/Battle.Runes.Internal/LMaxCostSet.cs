using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LMaxCostSet : BasicLevelRune
{
    public override Rune.RuneTarget targetMask { [Rva(0xda8710)] get { throw new NoImpl(0xda8710); } }
    [Rva(0xda86b0)] public LMaxCostSet() { }
    [Rva(0xda8510)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda8510); }
    [Rva(0xda8480)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda8480); }
}
