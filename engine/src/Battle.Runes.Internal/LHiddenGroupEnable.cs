using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LHiddenGroupEnable : BasicLevelRune
{
    [Rva(0xda7260)] public LHiddenGroupEnable() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda72c0)] get { throw new NoImpl(0xda72c0); } }
    [Rva(0xda70a0)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda70a0); }
    [Rva(0xda7200)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda7200); }
}
