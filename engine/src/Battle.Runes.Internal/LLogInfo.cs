using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class LLogInfo : BasicLevelRune
{
    public override Rune.RuneTarget targetMask { [Rva(0xda8420)] get { throw new NoImpl(0xda8420); } }
    [Rva(0xda8230)] public override void PreprocessLevelData(Torappu.LevelData levelData, Torappu.MapData mapData, ref Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xda8230); }
    [Rva(0xda8360)] public override void PreprocessLevelOptions(Torappu.LevelData.Options options) { throw new NoImpl(0xda8360); }
    [Rva(0xda83c0)] public LLogInfo() { }
}
