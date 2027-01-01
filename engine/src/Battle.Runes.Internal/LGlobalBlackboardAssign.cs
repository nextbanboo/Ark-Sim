using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LGlobalBlackboardAssign : BasicLevelRune
{
    public override Rune.RuneTarget targetMask { [Rva(0xda49b0)] get { throw new NoImpl(0xda49b0); } }
    [Rva(0xda46d0)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda46d0); }
    [Rva(0xda48f0)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda48f0); }
    [Rva(0xda4950)] public LGlobalBlackboardAssign() { }
}
