using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LCharacterLimitAdd : BasicLevelRune
{
    [Rva(0xda3590)] public LCharacterLimitAdd() { }
    public override Rune.RuneTarget targetMask { [Rva(0xda35f0)] get { throw new NoImpl(0xda35f0); } }
    [Rva(0xda34d0)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda34d0); }
    [Rva(0xda3440)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda3440); }
}
