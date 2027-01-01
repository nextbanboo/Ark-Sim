using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LDeployCostPostDelta : BasicLevelRune
{
    public override Rune.RuneTarget targetMask { [Rva(0xda3e40)] get { throw new NoImpl(0xda3e40); } }
    [Rva(0xda3de0)] public LDeployCostPostDelta() { }
    [Rva(0xda3ce0)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda3ce0); }
    [Rva(0xda3c50)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda3c50); }
}
