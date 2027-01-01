using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LCostIncreaseTimeMul : BasicLevelRune
{
    [Rva(0xda37a0)] public LCostIncreaseTimeMul() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda3800)] get { throw new NoImpl(0xda3800); } }
    [Rva(0xda36e0)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda36e0); }
    [Rva(0xda3650)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda3650); }
}
