using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LHiddenGroupDisable : BasicLevelRune
{
    [Rva(0xda6fe0)] public LHiddenGroupDisable() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda7040)] get { throw new NoImpl(0xda7040); } }
    [Rva(0xda6e20)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda6e20); }
    [Rva(0xda6f80)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda6f80); }
}
