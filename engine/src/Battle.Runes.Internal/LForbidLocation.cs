using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LForbidLocation : BasicLevelRune
{
    public override Rune.RuneTarget targetMask { [Rva(0xda4670)] get { throw new NoImpl(0xda4670); } }
    [Rva(0xda44a0)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda44a0); }
    [Rva(0xda45b0)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda45b0); }
    [Rva(0xda4610)] public LForbidLocation() { }
}
