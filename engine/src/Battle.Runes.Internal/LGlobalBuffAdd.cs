using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LGlobalBuffAdd : BasicLevelRune
{
    [Rva(0xda4ed0)] public LGlobalBuffAdd() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda4f30)] get { throw new NoImpl(0xda4f30); } }
    [Rva(0xda4d00)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda4d00); }
    [Rva(0xda4e70)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda4e70); }
}
