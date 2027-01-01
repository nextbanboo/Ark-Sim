using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LInitCostAdd : BasicLevelRune
{
    public override Rune.RuneTarget targetMask { [Rva(0xda7500)] get { throw new NoImpl(0xda7500); } }
    [Rva(0xda74a0)] public LInitCostAdd() { }
    [Rva(0xda73b0)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda73b0); }
    [Rva(0xda7320)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda7320); }
}
