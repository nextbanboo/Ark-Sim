using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LGlobalLevelScript : BasicLevelRune
{
    public override Rune.RuneTarget targetMask { [Rva(0xda6dc0)] get { throw new NoImpl(0xda6dc0); } }
    [Rva(0xda6b70)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda6b70); }
    [Rva(0xda6d00)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda6d00); }
    [Rva(0xda6d60)] public LGlobalLevelScript() { }
}
